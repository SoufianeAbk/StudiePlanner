using Microsoft.EntityFrameworkCore;
using StudiePlanner.Data;
using StudiePlanner.Models;
using StudiePlanner.ViewModels;

namespace StudiePlanner.Services;

public class OpdrachtService(ApplicationDbContext context, ILogger<OpdrachtService> logger) : IOpdrachtService
{
    public async Task<List<Opdracht>> GetAllAsync(string gebruikerId, OpdrachtFilter filter)
    {
        // LINQ in methodesyntax: de query groeit mee met de gekozen filter
        var opdrachten = context.Opdrachten
            .AsNoTracking()
            .Include(o => o.Vak)
            .Where(o => o.Vak!.GebruikerId == gebruikerId);

        if (filter.VakId is not null)
            opdrachten = opdrachten.Where(o => o.VakId == filter.VakId);

        if (filter.Status is not null)
            opdrachten = opdrachten.Where(o => o.Status == filter.Status);

        opdrachten = filter.Aflopend
            ? opdrachten.OrderByDescending(o => o.Deadline)
            : opdrachten.OrderBy(o => o.Deadline);

        return await opdrachten.ToListAsync();
    }

    public async Task<Opdracht?> GetByIdAsync(int id, string gebruikerId) =>
        await context.Opdrachten
            .Include(o => o.Vak)
            .Include(o => o.Studiesessies.OrderByDescending(s => s.Datum))
            .FirstOrDefaultAsync(o => o.Id == id && o.Vak!.GebruikerId == gebruikerId);

    public async Task<bool> CreateAsync(Opdracht opdracht, string gebruikerId)
    {
        var vak = await GetEigenVakAsync(opdracht.VakId, gebruikerId);
        if (vak is null) return false;

        // De databank bepaalt de id
        opdracht.Id = 0;
        opdracht.Vak = vak;

        context.Opdrachten.Add(opdracht);
        await context.SaveChangesAsync();
        logger.LogInformation("Opdracht {OpdrachtId} toegevoegd door gebruiker {GebruikerId}", opdracht.Id, gebruikerId);
        return true;
    }

    public async Task<bool> UpdateAsync(int id, Opdracht opdracht, string gebruikerId)
    {
        var bestaand = await GetByIdAsync(id, gebruikerId);
        var vak = await GetEigenVakAsync(opdracht.VakId, gebruikerId);
        if (bestaand is null || vak is null) return false;

        bestaand.Vak = vak;
        bestaand.Titel = opdracht.Titel;
        bestaand.Beschrijving = opdracht.Beschrijving;
        bestaand.Deadline = opdracht.Deadline;
        bestaand.Status = opdracht.Status;
        bestaand.Prioriteit = opdracht.Prioriteit;
        bestaand.GeschatteUren = opdracht.GeschatteUren;

        await context.SaveChangesAsync();
        logger.LogInformation("Opdracht {OpdrachtId} gewijzigd door gebruiker {GebruikerId}", id, gebruikerId);
        return true;
    }

    public async Task<bool> UpdateStatusAsync(int id, OpdrachtStatus status, string gebruikerId)
    {
        var opdracht = await GetByIdAsync(id, gebruikerId);
        if (opdracht is null) return false;

        opdracht.Status = status;
        await context.SaveChangesAsync();
        logger.LogInformation("Status van opdracht {OpdrachtId} gewijzigd naar {Status}", id, status);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, string gebruikerId)
    {
        var opdracht = await GetByIdAsync(id, gebruikerId);
        if (opdracht is null) return false;

        // De studiesessies zijn mee geladen en verdwijnen dus samen met de opdracht
        context.Opdrachten.Remove(opdracht);
        await context.SaveChangesAsync();
        logger.LogInformation("Opdracht {OpdrachtId} verwijderd door gebruiker {GebruikerId}", id, gebruikerId);
        return true;
    }

    private async Task<Vak?> GetEigenVakAsync(int vakId, string gebruikerId) =>
        await context.Vakken.FirstOrDefaultAsync(v => v.Id == vakId && v.GebruikerId == gebruikerId);
}
