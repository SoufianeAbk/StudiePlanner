using System.ComponentModel.DataAnnotations;
using StudiePlanner.Models;

namespace StudiePlanner.ViewModels;

/// <summary>Gegevens waarmee een ingelogde gebruiker het wachtwoord wijzigt.</summary>
public class ChangePasswordViewModel
{
    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [DataType(DataType.Password)]
    [Display(Name = "Huidig wachtwoord")]
    public string HuidigWachtwoord { get; set; } = string.Empty;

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
