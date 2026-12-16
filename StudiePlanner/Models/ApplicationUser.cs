using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace StudiePlanner.Models;

/// <summary>Gebruiker van de applicatie: de standaard IdentityUser met extra eigenschappen.</summary>
public class ApplicationUser : IdentityUser
{
    [Required, StringLength(50)]
    public string Voornaam { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Achternaam { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Opleiding { get; set; } = string.Empty;

    [Range(1, 6)]
    public int Studiejaar { get; set; }

    public DateTime RegistratieDatum { get; set; } = DateTime.Now;

    public DateTime? LaatsteLogin { get; set; }

    public List<Vak> Vakken { get; set; } = [];
}
