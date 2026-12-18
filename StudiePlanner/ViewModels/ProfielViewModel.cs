using System.ComponentModel.DataAnnotations;
using StudiePlanner.Models;

namespace StudiePlanner.ViewModels;

/// <summary>Persoonlijke gegevens die een gebruiker zelf kan wijzigen.</summary>
public class ProfielViewModel
{
    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [StringLength(50, ErrorMessage = Foutmelding.MaxLengte)]
    public string Voornaam { get; set; } = string.Empty;

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [StringLength(50, ErrorMessage = Foutmelding.MaxLengte)]
    public string Achternaam { get; set; } = string.Empty;

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [StringLength(100, ErrorMessage = Foutmelding.MaxLengte)]
    public string Opleiding { get; set; } = string.Empty;

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [Range(1, 6, ErrorMessage = Foutmelding.Bereik)]
    public int Studiejaar { get; set; }
}
