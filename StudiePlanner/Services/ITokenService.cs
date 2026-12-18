using StudiePlanner.Models;
using StudiePlanner.ViewModels;

namespace StudiePlanner.Services;

/// <summary>Maakt de JWT waarmee de mobiele app zich bij de API aanmeldt.</summary>
public interface ITokenService
{
    Task<TokenViewModel> CreateTokenAsync(ApplicationUser gebruiker);
}
