using Microsoft.EntityFrameworkCore;
using StudiePlanner.Data;
using StudiePlanner.Models;

namespace StudiePlanner.Services;

public class StudiesessieService(ApplicationDbContext context, ILogger<StudiesessieService> logger) : IStudiesessieService
{
    public async Task<List<Studiesessie>> GetAllAsync(string gebruikerId, int? opdrachtId = null) =>
        await context.Studiesessies
            .AsNoTracking()
            .Include(s => s.Opdracht)
            .Where(s => s.Opdracht!.Vak!.GebruikerId == gebruikerId)
            .Where(s => opdrachtId == null || s.OpdrachtId == opdrachtId)
            .OrderByDescending(s => s.Datum)
            .ToListAsync();

    public async Task<Studiesessie?> GetByIdAsync(int id, string gebruikerId) =>
        await context.Studiesessies
            .Include(s => s.Opdracht)
            .FirstOrDefaultAsync(s => s.Id == id && s.Opdracht!.Vak!.GebruikerId == gebruikerId);

    public async Task<bool> CreateAsync(Studiesessie sessie, string gebruikerId)
    {
        var opdracht = await GetEigenOpdrachtAsync(sessie.OpdrachtId, gebruikerId);
        if (opdracht is null) return false;

        // De databank bepaalt de id
        sessie.Id = 0;
        sessie.Opdracht = opdracht;

        context.Studiesessies.Add(sessie);
        await context.SaveChangesAsync();
        logger.LogInformation("Studiesessie {SessieId} toegevoegd door gebruiker {GebruikerId}", sessie.Id, gebruikerId);
        return true;
    }

    public async Task<bool> UpdateAsync(int id, Studiesessie sessie, string gebruikerId)
    {
        var bestaand = await GetByIdAsync(id, gebruikerId);
        var opdracht = await GetEigenOpdrachtAsync(sessie.OpdrachtId, gebruikerId);
        if (bestaand is null || opdracht is null) return false;

        bestaand.Opdracht = opdracht;
        bestaand.Datum = sessie.Datum;
        bestaand.DuurInMinuten = sessie.DuurInMinuten;
        bestaand.Notitie = sessie.Notitie;

        await context.SaveChangesAsync();
        logger.LogInformation("Studiesessie {SessieId} gewijzigd door gebruiker {GebruikerId}", id, gebruikerId);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, string gebruikerId)
    {
        var sessie = await GetByIdAsync(id, gebruikerId);
        if (sessie is null) return false;

        context.Studiesessies.Remove(sessie);
        await context.SaveChangesAsync();
        logger.LogInformation("Studiesessie {SessieId} verwijderd door gebruiker {GebruikerId}", id, gebruikerId);
        return true;
    }

    private async Task<Opdracht?> GetEigenOpdrachtAsync(int opdrachtId, string gebruikerId) =>
        await context.Opdrachten.FirstOrDefaultAsync(o => o.Id == opdrachtId && o.Vak!.GebruikerId == gebruikerId);
}
