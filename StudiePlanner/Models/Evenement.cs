using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace StudiePlanner.Models;

/// <summary>Evenement van een student, zoals een examen of de oplevering van een project.</summary>
public class Evenement : ZachtVerwijderbaar
{
    public int Id { get; set; }

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [StringLength(150, ErrorMessage = Foutmelding.MaxLengte)]
    [Display(Name = "Titel")]
    public string Titel { get; set; } = string.Empty;

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [DataType(DataType.Date)]
    [Display(Name = "Datum")]
    [JsonRequired]
    public DateOnly Datum { get; set; }

    // Berekend en dus niet bewaard in de databank
    public int DagenResterend => Datum.DayNumber - DateOnly.FromDateTime(DateTime.Today).DayNumber;

    public bool Verlopen => DagenResterend < 0;

    // De eigenaar wordt nooit via een formulier (BindNever) of de API (JsonIgnore) ingevuld
    [BindNever, JsonIgnore]
    public string GebruikerId { get; set; } = string.Empty;

    [BindNever, JsonIgnore]
    public ApplicationUser? Gebruiker { get; set; }
}
