using System.ComponentModel.DataAnnotations;
using StudiePlanner.Models;

namespace StudiePlanner.ViewModels;

/// <summary>Persoonlijke gegevens die een gebruiker zelf kan wijzigen.</summary>
public class ProfielViewModel
{
    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [StringLength(50, ErrorMessage = Foutmelding.MaxLengte)]
    [Display(Name = "Voornaam")]
    public string Voornaam { get; set; } = string.Empty;

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [StringLength(50, ErrorMessage = Foutmelding.MaxLengte)]
    [Display(Name = "Achternaam")]
    public string Achternaam { get; set; } = string.Empty;

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [StringLength(100, ErrorMessage = Foutmelding.MaxLengte)]
    [Display(Name = "Opleiding")]
    public string Opleiding { get; set; } = string.Empty;

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [Range(1, 6, ErrorMessage = Foutmelding.Bereik)]
    [Display(Name = "Studiejaar")]
    public int Studiejaar { get; set; }
}
