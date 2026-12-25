using System.ComponentModel.DataAnnotations;

namespace StudiePlanner.ViewModels;

/// <summary>Gebruiker in het gebruikersbeheer van de Admin.</summary>
public class GebruikerViewModel
{
    public string Id { get; set; } = string.Empty;
    [Display(Name = "Naam")]
    public string Naam { get; set; } = string.Empty;

    [Display(Name = "E-mailadres")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Rollen")]
    public List<string> Rollen { get; set; } = [];

    [Display(Name = "E-mail bevestigd")]
    public bool EmailBevestigd { get; set; }

    public bool Geblokkeerd { get; set; }

    [Display(Name = "Geregistreerd op")]
    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
    public DateTime RegistratieDatum { get; set; }

    [Display(Name = "Laatste login")]
    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    public DateTime? LaatsteLogin { get; set; }
}
