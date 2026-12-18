using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudiePlanner.Data;
using StudiePlanner.Identity;
using StudiePlanner.Models;
using StudiePlanner.ViewModels;

namespace StudiePlanner.Services;

public class GebruikerService(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    ILogger<GebruikerService> logger) : IGebruikerService
{
    public async Task<List<GebruikerViewModel>> GetAllAsync() =>
        await GetGebruikers().ToListAsync();

    public async Task<GebruikerViewModel?> GetByIdAsync(string id) =>
        await GetGebruikers().FirstOrDefaultAsync(g => g.Id == id);

    public async Task<bool> UpdateRollenAsync(string id, List<string> rollen)
    {
        var gebruiker = await userManager.FindByIdAsync(id);
        if (gebruiker is null) return false;

        var huidigeRollen = await userManager.GetRolesAsync(gebruiker);
        var gekozenRollen = Rollen.Alle.Intersect(rollen).ToList();

        await userManager.RemoveFromRolesAsync(gebruiker, huidigeRollen.Except(gekozenRollen));
        await userManager.AddToRolesAsync(gebruiker, gekozenRollen.Except(huidigeRollen));
        await userManager.UpdateSecurityStampAsync(gebruiker);

        logger.LogInformation("Rollen van {Email} gewijzigd naar: {Rollen}", gebruiker.Email, string.Join(", ", gekozenRollen));
        return true;
    }

    public async Task<bool> UpdateBlokkeringAsync(string id, bool geblokkeerd)
    {
        var gebruiker = await userManager.FindByIdAsync(id);
        if (gebruiker is null) return false;

        await userManager.SetLockoutEndDateAsync(gebruiker, geblokkeerd ? DateTimeOffset.MaxValue : null);
        await userManager.ResetAccessFailedCountAsync(gebruiker);

        // Een nieuwe beveiligingsstempel maakt bestaande cookies en tokens meteen ongeldig
        await userManager.UpdateSecurityStampAsync(gebruiker);

        logger.LogInformation("Blokkering van {Email} gewijzigd naar {Geblokkeerd}", gebruiker.Email, geblokkeerd);
        return true;
    }

    private IQueryable<GebruikerViewModel> GetGebruikers()
    {
        // Npgsql accepteert enkel tijdstippen in UTC
        var nu = DateTimeOffset.UtcNow;

        return context.Users
            .OrderBy(g => g.Achternaam)
            .ThenBy(g => g.Voornaam)
            .Select(g => new GebruikerViewModel
            {
                Id = g.Id,
                Naam = g.Voornaam + " " + g.Achternaam,
                Email = g.Email!,
                Rollen = context.UserRoles
                    .Where(ur => ur.UserId == g.Id)
                    .Join(context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name!)
                    .ToList(),
                EmailBevestigd = g.EmailConfirmed,
                Geblokkeerd = g.LockoutEnd > nu,
                RegistratieDatum = g.RegistratieDatum,
                LaatsteLogin = g.LaatsteLogin
            });
    }
}
