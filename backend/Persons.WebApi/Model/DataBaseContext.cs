using Microsoft.EntityFrameworkCore;

namespace Persons.WebApi.Model;

public sealed class DataBaseContext : DbContext
{
    public DbSet<Person> Persons { get; set; }
    
    public DataBaseContext(DbContextOptions<DataBaseContext> options)
        : base(options)
    {
        Database.EnsureCreated();
    }
}