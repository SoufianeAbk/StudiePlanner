using StudiePlanner.Models;

namespace StudiePlanner.Services;

/// <summary>Beheert de evenementen van een student. Een student ziet en wijzigt enkel de eigen evenementen.</summary>
public interface IEvenementService
{
    Task<List<Evenement>> GetAllAsync(string gebruikerId);
    Task<Evenement?> GetByIdAsync(int id, string gebruikerId);
    Task CreateAsync(Evenement evenement, string gebruikerId);
    Task<bool> UpdateAsync(int id, Evenement evenement, string gebruikerId);
    Task<bool> DeleteAsync(int id, string gebruikerId);
}
