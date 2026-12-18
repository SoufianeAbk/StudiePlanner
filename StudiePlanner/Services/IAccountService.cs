using Microsoft.AspNetCore.Identity;
using StudiePlanner.Models;
using StudiePlanner.ViewModels;

namespace StudiePlanner.Services;

/// <summary>Registratie, login en profiel. De website en de API gebruiken dezelfde regels.</summary>
public interface IAccountService
{
    /// <summary>Maakt een account aan met de rol Student.</summary>
    Task<IdentityResult> RegisterAsync(RegisterViewModel model);

    /// <summary>Verstuurt de bevestigingsmail. Geeft false terug als het versturen mislukt.</summary>
    Task<bool> SendConfirmationEmailAsync(string email);

    Task<IdentityResult> ConfirmEmailAsync(string gebruikerId, string token);

    /// <summary>Controleert wachtwoord, bevestigd e-mailadres en blokkering. Geeft de gebruiker of een foutmelding terug.</summary>
    Task<(ApplicationUser? Gebruiker, string? Fout)> CheckLoginAsync(LoginViewModel model);

    /// <summary>Logt in op de website. Geeft een foutmelding terug als dat niet lukt.</summary>
    Task<string?> LoginAsync(LoginViewModel model);

    Task LogoutAsync();

    /// <summary>Verstuurt de mail om een nieuw wachtwoord te kiezen. Geeft false terug als het versturen mislukt.</summary>
    Task<bool> SendPasswordResetEmailAsync(string email);

    Task<IdentityResult> ResetPasswordAsync(ResetPasswordViewModel model);
    Task<IdentityResult> ChangePasswordAsync(string gebruikerId, ChangePasswordViewModel model);

    Task<ProfielViewModel> GetProfielAsync(string gebruikerId);
    Task<IdentityResult> UpdateProfielAsync(string gebruikerId, ProfielViewModel model);
}
