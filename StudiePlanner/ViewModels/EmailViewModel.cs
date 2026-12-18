using System.ComponentModel.DataAnnotations;
using StudiePlanner.Models;

namespace StudiePlanner.ViewModels;

/// <summary>E-mailadres waarnaar een bevestigings- of herstelmail verstuurd wordt.</summary>
public class EmailViewModel
{
    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [EmailAddress(ErrorMessage = "Vul een geldig e-mailadres in.")]
    [Display(Name = "E-mailadres")]
    public string Email { get; set; } = string.Empty;
}
