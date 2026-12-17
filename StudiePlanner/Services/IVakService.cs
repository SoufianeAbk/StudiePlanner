using StudiePlanner.Models;

namespace StudiePlanner.Services;

/// <summary>Beheert de vakken van een student. Vakken van anderen worden nooit teruggegeven of gewijzigd.</summary>
public interface IVakService
{
    Task<List<Vak>> GetAllAsync(string gebruikerId);
    Task<Vak?> GetByIdAsync(int id, string gebruikerId);
    Task CreateAsync(Vak vak, string gebruikerId);
    Task<bool> UpdateAsync(int id, Vak vak, string gebruikerId);
    Task<bool> DeleteAsync(int id, string gebruikerId);
}
