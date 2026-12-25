using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace StudiePlanner.Models;

/// <summary>Vak van een student.</summary>
public class Vak : ZachtVerwijderbaar
{
    public int Id { get; set; }

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [StringLength(100, ErrorMessage = Foutmelding.MaxLengte)]
    [Display(Name = "Naam")]
    public string Naam { get; set; } = string.Empty;

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [StringLength(20, ErrorMessage = Foutmelding.MaxLengte)]
    [Display(Name = "Code")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [Range(1, 60, ErrorMessage = Foutmelding.Bereik)]
    [Display(Name = "Studiepunten")]
    public int Studiepunten { get; set; }

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [Range(1, 2, ErrorMessage = Foutmelding.Bereik)]
    [Display(Name = "Semester")]
    public int Semester { get; set; }

    // Relaties worden nooit via een formulier (BindNever) of de API (JsonIgnore) ingevuld
    [BindNever, JsonIgnore]
    public string GebruikerId { get; set; } = string.Empty;

    [BindNever, JsonIgnore]
    public ApplicationUser? Gebruiker { get; set; }

    [BindNever, JsonIgnore]
    public List<Opdracht> Opdrachten { get; set; } = [];
}
