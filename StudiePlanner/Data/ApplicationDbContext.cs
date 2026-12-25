using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using StudiePlanner.Models;

namespace StudiePlanner.Data;

/// <summary>Databankcontext met de Identity-tabellen en de eigen tabellen.</summary>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Vak> Vakken => Set<Vak>();
    public DbSet<Opdracht> Opdrachten => Set<Opdracht>();
    public DbSet<Studiesessie> Studiesessies => Set<Studiesessie>();
    public DbSet<Evenement> Evenementen => Set<Evenement>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Een eigen schema: tabellen in het schema 'public' van Supabase zijn ook via de publieke Data API bereikbaar
        builder.HasDefaultSchema("studieplanner");

        // Soft delete: verwijderde rijen komen in geen enkele query meer voor
        builder.Entity<Vak>().HasQueryFilter(v => v.VerwijderdOp == null);
        builder.Entity<Opdracht>().HasQueryFilter(o => o.VerwijderdOp == null);
        builder.Entity<Studiesessie>().HasQueryFilter(s => s.VerwijderdOp == null);
        builder.Entity<Evenement>().HasQueryFilter(e => e.VerwijderdOp == null);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        MarkeerVerwijderdeRijen();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        MarkeerVerwijderdeRijen();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    // Een Remove wordt een update met een verwijderdatum, in plaats van een echte DELETE
    private void MarkeerVerwijderdeRijen()
    {
        foreach (var rij in ChangeTracker.Entries<ZachtVerwijderbaar>().Where(r => r.State == EntityState.Deleted))
        {
            rij.Entity.VerwijderdOp = DateTime.Now;
            rij.State = EntityState.Modified;
        }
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
