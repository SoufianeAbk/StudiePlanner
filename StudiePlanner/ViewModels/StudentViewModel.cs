using System.ComponentModel.DataAnnotations;

namespace StudiePlanner.ViewModels;

/// <summary>Student in het overzicht van de begeleider.</summary>
public class StudentViewModel
{
    public string Id { get; set; } = string.Empty;
    [Display(Name = "Naam")]
    public string Naam { get; set; } = string.Empty;

    [Display(Name = "E-mailadres")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Opleiding")]
    public string Opleiding { get; set; } = string.Empty;

    [Display(Name = "Studiejaar")]
    public int Studiejaar { get; set; }

    [Display(Name = "Openstaande opdrachten")]
    public int AantalOpenstaand { get; set; }

    [Display(Name = "Te late opdrachten")]
    public int AantalTeLaat { get; set; }
}
