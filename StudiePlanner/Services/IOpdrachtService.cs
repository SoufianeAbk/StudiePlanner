using StudiePlanner.Models;
using StudiePlanner.ViewModels;

namespace StudiePlanner.Services;

/// <summary>Beheert de opdrachten van een student. Opdrachten van anderen worden nooit teruggegeven of gewijzigd.</summary>
public interface IOpdrachtService
{
    Task<List<Opdracht>> GetAllAsync(string gebruikerId, OpdrachtFilter filter);
    Task<Opdracht?> GetByIdAsync(int id, string gebruikerId);

    /// <summary>Geeft false terug als het gekozen vak niet van de student is.</summary>
    Task<bool> CreateAsync(Opdracht opdracht, string gebruikerId);

    /// <summary>Geeft false terug als de opdracht of het gekozen vak niet van de student is.</summary>
    Task<bool> UpdateAsync(int id, Opdracht opdracht, string gebruikerId);

    Task<bool> UpdateStatusAsync(int id, OpdrachtStatus status, string gebruikerId);
    Task<bool> DeleteAsync(int id, string gebruikerId);
}
