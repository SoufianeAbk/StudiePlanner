using StudiePlanner.Models;

namespace StudiePlanner.Services;

/// <summary>Beheert de gelogde studietijd van een student. Sessies van anderen worden nooit teruggegeven of gewijzigd.</summary>
public interface IStudiesessieService
{
    Task<List<Studiesessie>> GetAllAsync(string gebruikerId, int? opdrachtId = null);
    Task<Studiesessie?> GetByIdAsync(int id, string gebruikerId);

    /// <summary>Geeft false terug als de gekozen opdracht niet van de student is.</summary>
    Task<bool> CreateAsync(Studiesessie sessie, string gebruikerId);

    /// <summary>Geeft false terug als de sessie of de gekozen opdracht niet van de student is.</summary>
    Task<bool> UpdateAsync(int id, Studiesessie sessie, string gebruikerId);

    Task<bool> DeleteAsync(int id, string gebruikerId);
}
