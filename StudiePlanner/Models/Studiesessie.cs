using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace StudiePlanner.Models;

/// <summary>Studietijd die een student voor een opdracht gelogd heeft.</summary>
public class Studiesessie : ZachtVerwijderbaar
{
    public int Id { get; set; }

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [Display(Name = "Opdracht")]
    public int OpdrachtId { get; set; }

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [DataType(DataType.Date)]
    [Display(Name = "Datum")]
    [JsonRequired]
    public DateOnly Datum { get; set; }

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [Range(1, 1440, ErrorMessage = Foutmelding.Bereik)]
    [Display(Name = "Duur in minuten")]
    public int DuurInMinuten { get; set; }

    [StringLength(500, ErrorMessage = Foutmelding.MaxLengte)]
    [Display(Name = "Notitie")]
    public string? Notitie { get; set; }

    // Zo hoeft de mobiele app de opdracht niet apart op te vragen
    public string? OpdrachtTitel => Opdracht?.Titel;

    // De relatie wordt nooit via een formulier (BindNever) of de API (JsonIgnore) ingevuld
    [BindNever, JsonIgnore]
    public Opdracht? Opdracht { get; set; }
}
