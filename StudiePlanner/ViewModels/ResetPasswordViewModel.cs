using System.ComponentModel.DataAnnotations;
using StudiePlanner.Models;

namespace StudiePlanner.ViewModels;

/// <summary>Nieuw wachtwoord na het volgen van de link in de herstelmail.</summary>
public class ResetPasswordViewModel
{
    [Required]
    public string GebruikerId { get; set; } = string.Empty;

    [Required]
    public string Token { get; set; } = string.Empty;

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [DataType(DataType.Password)]
    [Display(Name = "Nieuw wachtwoord")]
    public string NieuwWachtwoord { get; set; } = string.Empty;

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [Compare(nameof(NieuwWachtwoord), ErrorMessage = "De wachtwoorden komen niet overeen.")]
    [DataType(DataType.Password)]
    [Display(Name = "Nieuw wachtwoord bevestigen")]
    public string WachtwoordBevestiging { get; set; } = string.Empty;
}
