using System.ComponentModel.DataAnnotations;
using StudiePlanner.Models;

namespace StudiePlanner.ViewModels;

/// <summary>Gegevens voor een nieuw account: het profiel met een e-mailadres en wachtwoord.</summary>
public class RegisterViewModel : ProfielViewModel
{
    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [EmailAddress(ErrorMessage = "Vul een geldig e-mailadres in.")]
    [StringLength(256, ErrorMessage = Foutmelding.MaxLengte)]
    [Display(Name = "E-mailadres")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [DataType(DataType.Password)]
    [Display(Name = "Wachtwoord")]
    public string Wachtwoord { get; set; } = string.Empty;

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [Compare(nameof(Wachtwoord), ErrorMessage = "De wachtwoorden komen niet overeen.")]
    [DataType(DataType.Password)]
    [Display(Name = "Wachtwoord bevestigen")]
    public string WachtwoordBevestiging { get; set; } = string.Empty;
}
