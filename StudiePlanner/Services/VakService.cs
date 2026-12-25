using Microsoft.EntityFrameworkCore;
using StudiePlanner.Data;
using StudiePlanner.Models;

namespace StudiePlanner.Services;

public class VakService(ApplicationDbContext context, ILogger<VakService> logger) : IVakService
{
    public async Task<List<Vak>> GetAllAsync(string gebruikerId) =>
        await context.Vakken
            .AsNoTracking()
            .Where(v => v.GebruikerId == gebruikerId)
            .OrderBy(v => v.Semester)
            .ThenBy(v => v.Naam)
            .ToListAsync();

    public async Task<Vak?> GetByIdAsync(int id, string gebruikerId) =>
        await context.Vakken
            .Include(v => v.Opdrachten.OrderBy(o => o.Deadline))
            .FirstOrDefaultAsync(v => v.Id == id && v.GebruikerId == gebruikerId);

    public async Task CreateAsync(Vak vak, string gebruikerId)
    {
        // De databank bepaalt de id, de ingelogde gebruiker wordt eigenaar
        vak.Id = 0;
        vak.GebruikerId = gebruikerId;

        context.Vakken.Add(vak);
        await context.SaveChangesAsync();
        logger.LogInformation("Vak {VakId} toegevoegd door gebruiker {GebruikerId}", vak.Id, gebruikerId);
    }

    public async Task<bool> UpdateAsync(int id, Vak vak, string gebruikerId)
    {
        var bestaand = await GetByIdAsync(id, gebruikerId);
        if (bestaand is null) return false;

        bestaand.Naam = vak.Naam;
        bestaand.Code = vak.Code;
        bestaand.Studiepunten = vak.Studiepunten;
        bestaand.Semester = vak.Semester;

        await context.SaveChangesAsync();
        logger.LogInformation("Vak {VakId} gewijzigd door gebruiker {GebruikerId}", id, gebruikerId);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, string gebruikerId)
    {
        // De opdrachten en studiesessies worden mee geladen, zodat ze samen met het vak verdwijnen
        var vak = await context.Vakken
            .Include(v => v.Opdrachten)
            .ThenInclude(o => o.Studiesessies)
            .FirstOrDefaultAsync(v => v.Id == id && v.GebruikerId == gebruikerId);
        if (vak is null) return false;

        context.Vakken.Remove(vak);
        await context.SaveChangesAsync();
        logger.LogInformation("Vak {VakId} verwijderd door gebruiker {GebruikerId}", id, gebruikerId);
        return true;
    }
}
