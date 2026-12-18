using StudiePlanner.ViewModels;

namespace StudiePlanner.Services;

/// <summary>Gebruikersbeheer voor de Admin.</summary>
public interface IGebruikerService
{
    Task<List<GebruikerViewModel>> GetAllAsync();
    Task<GebruikerViewModel?> GetByIdAsync(string id);

    /// <summary>Geeft de gebruiker precies de gekozen rollen.</summary>
    Task<bool> UpdateRollenAsync(string id, List<string> rollen);

    Task<bool> UpdateBlokkeringAsync(string id, bool geblokkeerd);
}
