using System.ComponentModel.DataAnnotations;
using StudiePlanner.Models;

namespace StudiePlanner.ViewModels;

/// <summary>Gegevens om in te loggen.</summary>
public class LoginViewModel
{
    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [EmailAddress(ErrorMessage = "Vul een geldig e-mailadres in.")]
    [Display(Name = "E-mailadres")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [DataType(DataType.Password)]
    [Display(Name = "Wachtwoord")]
    public string Wachtwoord { get; set; } = string.Empty;

    [Display(Name = "Ingelogd blijven")]
    public bool IngelogdBlijven { get; set; }
}
