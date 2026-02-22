using System;
using System.Collections.Generic;
using System.Threading;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;

using Persons.WebApi;
using Persons.WebApi.Model;

const string version = "v1";
const string corsPolicyName = "MyAllowSpecificOrigins";

var cts = new CancellationTokenSource();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: corsPolicyName,
        policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
});

var connection = builder.Configuration.GetConnectionString("DefaultConnection");
if (connection == null)
    throw new ConnectionStringException("Строка подключения не найдена");
builder.Services.AddDbContext<DataBaseContext>(options => options.UseSqlite(connection));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc(version,
        new OpenApiInfo { Title = builder.Environment.ApplicationName, Version = version });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint($"/swagger/{version}/swagger.json",
        $"{builder.Environment.ApplicationName} {version}"));
}

app.UseHttpsRedirection();

app.UseCors(corsPolicyName);

var api = app.MapGroup($"/api/{version}/persons");
api.MapGet("/", async (DataBaseContext context) =>
    {
        var persons = await context.Persons.ToListAsync(cts.Token);
        return persons.Count == 0
            ? Results.NotFound()
            : Results.Ok(persons);
    })
    .WithName("GetPersons")
    .Produces<List<Person>>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound);

api.MapGet("/{id:guid}", async (Guid id, DataBaseContext context) =>
    {
        try
        {
            var person = await context.Persons.SingleOrDefaultAsync(p => p.Id == id, cts.Token);
            return person == null
                ? Results.NotFound()
                : Results.Ok(person);
        }
        catch (Exception e)
        {
            return Results.BadRequest(e.Message);
        }
    })
    .WithName("GetPerson")
    .Produces<Person>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound)
    .Produces(StatusCodes.Status400BadRequest);

api.MapPost("/", async (Person person, DataBaseContext context) =>
    {
        await context.Persons.AddAsync(person, cts.Token);
        await context.SaveChangesAsync(cts.Token);

        return Results.Created($"/api/v1/persons/{person.Id}", person);
    })
    .WithName("AddPerson")
    .Produces<Person>(StatusCodes.Status201Created);

api.MapDelete("/{id:guid}", async (Guid id, DataBaseContext context) =>
    {
        try
        {
            var person = await context.Persons.SingleOrDefaultAsync(p => p.Id == id, cts.Token);
            if (person == null) return Results.NotFound();

            context.Persons.Remove(person);
            await context.SaveChangesAsync(cts.Token);
            return Results.Ok();
        }
        catch (Exception e)
        {
            return Results.BadRequest(e.Message);
        }
    })
    .WithName("DeletePerson")
    .Produces(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound)
    .Produces(StatusCodes.Status400BadRequest);

//BUG "The instance of entity type 'Person' cannot be tracked because another instance with the same key value for {'Id'} is already being tracked. When attaching existing entities, ensure that only one entity instance with a given key value is attached. Consider using 'DbContextOptionsBuilder.EnableSensitiveDataLogging' to see the conflicting key values."
api.MapPut("/", async (Person newPerson, DataBaseContext context) =>
    {
        try
        {
            var person =
                await context.Persons.SingleOrDefaultAsync(p => p.Id == newPerson.Id, cts.Token);
            if (person == null) return Results.NotFound();

            context.Persons.Update(newPerson); //TODO Проверить как работает
            await context.SaveChangesAsync(cts.Token);

            return Results.Ok();
        }
        catch (Exception e)
        {
            return Results.BadRequest(e.Message);
        }
    })
    .WithName("UpdatePerson")
    .Produces(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound)
    .Produces(StatusCodes.Status400BadRequest);

await app.RunAsync();