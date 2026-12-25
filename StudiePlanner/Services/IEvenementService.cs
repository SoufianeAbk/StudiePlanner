using StudiePlanner.Models;

namespace StudiePlanner.Services;

/// <summary>Beheert de evenementen van een student. Een student ziet en verwijdert enkel de eigen evenementen.</summary>
public interface IEvenementService
{
    Task<List<Evenement>> GetAllAsync(string gebruikerId);
    Task<bool> DeleteAsync(int id, string gebruikerId);
}
