using Microsoft.EntityFrameworkCore;
using StudiePlanner.Data;
using StudiePlanner.Models;

namespace StudiePlanner.Services;

public class EvenementService(ApplicationDbContext context, ILogger<EvenementService> logger) : IEvenementService
{
    public async Task<List<Evenement>> GetAllAsync(string gebruikerId)
    {
        var vandaag = DateOnly.FromDateTime(DateTime.Today);

        // De komende evenementen staan bovenaan, de verlopen onderaan
        return await context.Evenementen
            .AsNoTracking()
            .Where(e => e.GebruikerId == gebruikerId)
            .OrderBy(e => e.Datum < vandaag)
            .ThenBy(e => e.Datum)
            .ToListAsync();
    }

    public async Task<Evenement?> GetByIdAsync(int id, string gebruikerId) =>
        await context.Evenementen
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id && e.GebruikerId == gebruikerId);

    public async Task CreateAsync(Evenement evenement, string gebruikerId)
    {
        // De databank bepaalt de id, de ingelogde gebruiker wordt eigenaar
        evenement.Id = 0;
        evenement.GebruikerId = gebruikerId;

        context.Evenementen.Add(evenement);
        await context.SaveChangesAsync();
        logger.LogInformation("Evenement {EvenementId} toegevoegd door gebruiker {GebruikerId}", evenement.Id, gebruikerId);
    }

    public async Task<bool> UpdateAsync(int id, Evenement evenement, string gebruikerId)
    {
        var bestaand = await context.Evenementen
            .FirstOrDefaultAsync(e => e.Id == id && e.GebruikerId == gebruikerId);
        if (bestaand is null) return false;

        bestaand.Titel = evenement.Titel;
        bestaand.Datum = evenement.Datum;

        await context.SaveChangesAsync();
        logger.LogInformation("Evenement {EvenementId} gewijzigd door gebruiker {GebruikerId}", id, gebruikerId);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, string gebruikerId)
    {
        var evenement = await context.Evenementen
            .FirstOrDefaultAsync(e => e.Id == id && e.GebruikerId == gebruikerId);
        if (evenement is null) return false;

        context.Evenementen.Remove(evenement);
        await context.SaveChangesAsync();
        logger.LogInformation("Evenement {EvenementId} verwijderd door gebruiker {GebruikerId}", id, gebruikerId);
        return true;
    }
}
