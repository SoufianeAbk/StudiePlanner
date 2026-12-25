using Microsoft.EntityFrameworkCore;
using StudiePlanner.Data;
using StudiePlanner.Models;
using StudiePlanner.ViewModels;

namespace StudiePlanner.Services;

public class DashboardService(ApplicationDbContext context, IEvenementService evenementService) : IDashboardService
{
    private const int AantalKomendeDeadlines = 5;

    public async Task<DashboardViewModel> GetAsync(string gebruikerId)
    {
        var openOpdrachten = await context.Opdrachten
            .AsNoTracking()
            .Include(o => o.Vak)
            .Where(o => o.Vak!.GebruikerId == gebruikerId && o.Status != OpdrachtStatus.Afgerond)
            .OrderBy(o => o.Deadline)
            .ToListAsync();

        // LINQ in querysyntax: per vak het aantal afgeronde opdrachten
        var voortgang =
            from vak in context.Vakken
            where vak.GebruikerId == gebruikerId
            orderby vak.Naam
            select new VakVoortgangViewModel
            {
                VakId = vak.Id,
                VakNaam = vak.Naam,
                Afgerond = vak.Opdrachten.Count(o => o.Status == OpdrachtStatus.Afgerond),
                Totaal = vak.Opdrachten.Count
            };

        var vandaag = DateOnly.FromDateTime(DateTime.Today);
        var weekGeleden = vandaag.AddDays(-7);

        return new DashboardViewModel
        {
            TeLaat = openOpdrachten.Where(o => o.Urgentie == Urgentie.TeLaat).ToList(),
            KomendeDeadlines = openOpdrachten.Where(o => o.Urgentie != Urgentie.TeLaat).Take(AantalKomendeDeadlines).ToList(),
            Evenementen = await evenementService.GetAllAsync(gebruikerId),
            Voortgang = await voortgang.ToListAsync(),
            StudietijdInMinuten = await context.Studiesessies
                .Where(s => s.Opdracht!.Vak!.GebruikerId == gebruikerId)
                .Where(s => s.Datum > weekGeleden && s.Datum <= vandaag)
                .SumAsync(s => s.DuurInMinuten)
        };
    }
}
