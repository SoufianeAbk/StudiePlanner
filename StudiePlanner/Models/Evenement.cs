using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StudiePlanner.Models;

/// <summary>Evenement van een student, zoals een examen of de oplevering van een project.</summary>
public class Evenement : ZachtVerwijderbaar
{
    public int Id { get; set; }

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [StringLength(150, ErrorMessage = Foutmelding.MaxLengte)]
    [Display(Name = "Titel")]
    public string Titel { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateOnly Datum { get; set; }

    // Berekend en dus niet bewaard in de databank
    public int DagenResterend => Datum.DayNumber - DateOnly.FromDateTime(DateTime.Today).DayNumber;

    public bool Verlopen => DagenResterend < 0;

    // De eigenaar is nooit zichtbaar in de API (JsonIgnore)
    [JsonIgnore]
    public string GebruikerId { get; set; } = string.Empty;

    [JsonIgnore]
    public ApplicationUser? Gebruiker { get; set; }
}
