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
