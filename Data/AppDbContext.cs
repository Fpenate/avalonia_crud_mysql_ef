using crud_persona.Models;
using Microsoft.EntityFrameworkCore;

namespace crud_persona.Data;

public class AppDbContext:DbContext
{
    public DbSet<Persona> Personas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connectionString = "server=localhost;database=personadb;user=root;password=root;";
        optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
    }
}