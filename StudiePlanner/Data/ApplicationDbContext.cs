using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using StudiePlanner.Models;

namespace StudiePlanner.Data;

/// <summary>Databankcontext met de Identity-tabellen en de drie eigen tabellen.</summary>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Vak> Vakken => Set<Vak>();
    public DbSet<Opdracht> Opdrachten => Set<Opdracht>();
    public DbSet<Studiesessie> Studiesessies => Set<Studiesessie>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Een eigen schema: tabellen in het schema 'public' van Supabase zijn ook via de publieke Data API bereikbaar
        builder.HasDefaultSchema("studieplanner");
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // De applicatie rekent met lokale tijd. PostgreSQL bewaart die zonder tijdzone
        configurationBuilder.Properties<DateTime>()
            .HaveColumnType("timestamp without time zone")
            .HaveConversion<LokaleTijdConverter>();
    }

    // Npgsql weigert een DateTime met Kind=Utc in een kolom zonder tijdzone, bijvoorbeeld een deadline uit de API
    private class LokaleTijdConverter()
        : ValueConverter<DateTime, DateTime>(datum => DateTime.SpecifyKind(datum, DateTimeKind.Unspecified), datum => datum);
}
