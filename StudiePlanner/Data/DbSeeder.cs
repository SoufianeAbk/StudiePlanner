using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudiePlanner.Identity;
using StudiePlanner.Models;

namespace StudiePlanner.Data;

/// <summary>Migreert de databank bij het opstarten en vult elke lege tabel met testgegevens.</summary>
public class DbSeeder(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IConfiguration configuration,
    ILogger<DbSeeder> logger)
{
    private static readonly (string Email, string Voornaam, string Achternaam, string Opleiding, int Studiejaar, string Rol)[] Accounts =
    [
        ("admin@studieplanner.test", "Anna", "Admin", "Toegepaste Informatica", 3, Rollen.Admin),
        ("begeleider@studieplanner.test", "Bert", "Begeleider", "Toegepaste Informatica", 3, Rollen.Begeleider),
        ("lina@studieplanner.test", "Lina", "Peeters", "Toegepaste Informatica", 2, Rollen.Student),
        ("noah@studieplanner.test", "Noah", "Janssens", "Toegepaste Informatica", 1, Rollen.Student),
        ("yasmine@studieplanner.test", "Yasmine", "El Amrani", "Bedrijfsmanagement", 3, Rollen.Student)
    ];

    private static readonly (string Naam, string Code, int Studiepunten, int Semester)[] Vakken =
    [
        ("Code Automation", "CAU310", 5, 1),
        (".NET Mobile", "NMO320", 6, 2),
        (".NET Fundamentals", "NFU110", 6, 1),
        ("Advanced Web Technologies", "AWT330", 6, 2),
        ("Application Architecture", "AAR340", 5, 1)
    ];

    // De deadline is het aantal dagen vanaf vandaag, zodat elke urgentie voorkomt
    private static readonly (string Titel, string Beschrijving, int Deadline, OpdrachtStatus Status, Prioriteit Prioriteit, int Uren)[] Opdrachten =
    [
        ("Inleidende oefeningen", "Oefeningen van de eerste drie lessen.", -14, OpdrachtStatus.Afgerond, Prioriteit.Laag, 4),
        ("Tussentijds verslag", "Verslag van maximaal vijf pagina's.", -2, OpdrachtStatus.Bezig, Prioriteit.Hoog, 8),
        ("Groepspresentatie", "Presentatie van tien minuten met het team.", 2, OpdrachtStatus.Bezig, Prioriteit.Normaal, 6),
        ("Eindproject", "Volledig uitgewerkt project met documentatie.", 30, OpdrachtStatus.NogTeStarten, Prioriteit.Hoog, 40)
    ];

    // Testgegevens komen enkel bij de testaccounts terecht, nooit bij echte gebruikers
    private static readonly string[] TestEmails = Accounts
        .Where(a => a.Rol == Rollen.Student)
        .Select(a => a.Email)
        .ToArray();

    public async Task SeedAsync()
    {
        try
        {
            await context.Database.MigrateAsync();
            await SeedRollenAsync();
            await SeedAccountsAsync();
            await SeedGebruikersrollenAsync();
            await SeedVakkenAsync();
            await SeedOpdrachtenAsync();
            await SeedStudiesessiesAsync();
            await SeedEvenementenAsync();
        }
        catch (Exception fout)
        {
            // De applicatie start ook zonder databank: bezoekers krijgen dan een foutpagina
            logger.LogCritical(fout, "De databank kon niet gemigreerd of gevuld worden");
        }
    }

    private async Task SeedRollenAsync()
    {
        foreach (var rol in Rollen.Alle)
        {
            if (!await roleManager.RoleExistsAsync(rol))
                await roleManager.CreateAsync(new IdentityRole(rol));
        }
    }

    private async Task SeedAccountsAsync()
    {
        var wachtwoord = configuration["Seed:Wachtwoord"];
        if (string.IsNullOrEmpty(wachtwoord))
        {
            logger.LogWarning("Geen testaccounts aangemaakt: 'Seed:Wachtwoord' is niet ingesteld");
            return;
        }

        foreach (var account in Accounts)
        {
            if (await userManager.FindByEmailAsync(account.Email) is not null) continue;

            var gebruiker = new ApplicationUser
            {
                UserName = account.Email,
                Email = account.Email,
                EmailConfirmed = true,
                Voornaam = account.Voornaam,
                Achternaam = account.Achternaam,
                Opleiding = account.Opleiding,
                Studiejaar = account.Studiejaar
            };

            var resultaat = await userManager.CreateAsync(gebruiker, wachtwoord);
            if (resultaat.Succeeded)
                await userManager.AddToRoleAsync(gebruiker, account.Rol);
            else
                logger.LogError("Testaccount {Email} niet aangemaakt: {Resultaat}", account.Email, resultaat);
        }
    }

    // Geeft bestaande testaccounts hun rol terug als alle toegekende rollen verdwenen zijn
    private async Task SeedGebruikersrollenAsync()
    {
        if (await context.UserRoles.AnyAsync()) return;

        foreach (var account in Accounts)
        {
            if (await userManager.FindByEmailAsync(account.Email) is { } gebruiker)
                await userManager.AddToRoleAsync(gebruiker, account.Rol);
        }
    }

    private async Task SeedVakkenAsync()
    {
        if (await context.Vakken.IgnoreQueryFilters().AnyAsync()) return;

        var studenten = await context.Users.Where(u => TestEmails.Contains(u.Email)).ToListAsync();
        foreach (var student in studenten)
        {
            context.Vakken.AddRange(Vakken.Select(v => new Vak
            {
                GebruikerId = student.Id,
                Naam = v.Naam,
                Code = v.Code,
                Studiepunten = v.Studiepunten,
                Semester = v.Semester
            }));
        }
        await context.SaveChangesAsync();
    }

    private async Task SeedOpdrachtenAsync()
    {
        if (await context.Opdrachten.IgnoreQueryFilters().AnyAsync()) return;

        // Elke deadline valt om 23:59
        var eindeVandaag = DateTime.Today.AddDays(1).AddMinutes(-1);
        var vakken = await context.Vakken.Where(v => TestEmails.Contains(v.Gebruiker!.Email)).ToListAsync();
        foreach (var vak in vakken)
        {
            context.Opdrachten.AddRange(Opdrachten.Select(o => new Opdracht
            {
                VakId = vak.Id,
                Titel = o.Titel,
                Beschrijving = o.Beschrijving,
                Deadline = eindeVandaag.AddDays(o.Deadline + vak.Semester),
                Status = o.Status,
                Prioriteit = o.Prioriteit,
                GeschatteUren = o.Uren
            }));
        }
        await context.SaveChangesAsync();
    }

    // Elke student krijgt de evenementen van dit studiejaar, ook een echte gebruiker
    private async Task SeedEvenementenAsync()
    {
        if (await context.Evenementen.IgnoreQueryFilters().AnyAsync()) return;

        foreach (var student in await userManager.GetUsersInRoleAsync(Rollen.Student))
            context.Evenementen.AddRange(StandaardEvenementen.VoorGebruiker(student.Id));

        await context.SaveChangesAsync();
    }

    private async Task SeedStudiesessiesAsync()
    {
        if (await context.Studiesessies.IgnoreQueryFilters().AnyAsync()) return;

        var opdrachten = await context.Opdrachten
            .Where(o => TestEmails.Contains(o.Vak!.Gebruiker!.Email) && o.Status != OpdrachtStatus.NogTeStarten)
            .ToListAsync();

        foreach (var opdracht in opdrachten)
        {
            // Drie sessies in de dagen voor de deadline, maar nooit in de toekomst
            var laatsteDag = opdracht.Deadline < DateTime.Now ? opdracht.Deadline : DateTime.Now;

            context.Studiesessies.AddRange(Enumerable.Range(1, 3).Select(nummer => new Studiesessie
            {
                OpdrachtId = opdracht.Id,
                Datum = DateOnly.FromDateTime(laatsteDag.AddDays(-2 * nummer)),
                DuurInMinuten = 30 * nummer,
                Notitie = $"Gewerkt aan '{opdracht.Titel}'"
            }));
        }
        await context.SaveChangesAsync();
    }
}
