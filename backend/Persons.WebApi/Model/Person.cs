using System;

namespace Persons.WebApi.Model;

public record Person
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public required string LastName { get; init; }
    public required string FirstName { get; init; }
    public required DateTime DateOfBirth { get; init; }
}