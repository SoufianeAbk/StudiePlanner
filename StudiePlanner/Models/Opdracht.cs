using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace StudiePlanner.Models;

/// <summary>Opdracht van een vak, met een deadline.</summary>
public class Opdracht : ZachtVerwijderbaar
{
    // Een deadline binnen dit aantal dagen is dringend
    private const int DagenDringend = 3;

    public int Id { get; set; }

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [Display(Name = "Vak")]
    public int VakId { get; set; }

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [StringLength(100, ErrorMessage = Foutmelding.MaxLengte)]
    [Display(Name = "Titel")]
    public string Titel { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = Foutmelding.MaxLengte)]
    [DataType(DataType.MultilineText)]
    [Display(Name = "Beschrijving")]
    public string? Beschrijving { get; set; }

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    [Display(Name = "Deadline")]
    [JsonRequired]
    public DateTime Deadline { get; set; }

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [Display(Name = "Status")]
    public OpdrachtStatus Status { get; set; }

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [Display(Name = "Prioriteit")]
    public Prioriteit Prioriteit { get; set; }

    [Required(ErrorMessage = Foutmelding.Verplicht)]
    [Range(1, 500, ErrorMessage = Foutmelding.Bereik)]
    [Display(Name = "Geschatte uren")]
    public int GeschatteUren { get; set; }

    // Berekend en dus niet bewaard in de databank
    [Display(Name = "Urgentie")]
    public Urgentie Urgentie =>
        Status == OpdrachtStatus.Afgerond ? Urgentie.Afgerond
        : Deadline < DateTime.Now ? Urgentie.TeLaat
        : Deadline <= DateTime.Now.AddDays(DagenDringend) ? Urgentie.Dringend
        : Urgentie.OpSchema;

    // Zo hoeft de mobiele app het vak niet apart op te vragen
    public string? VakNaam => Vak?.Naam;

    // Relaties worden nooit via een formulier (BindNever) of de API (JsonIgnore) ingevuld
    [BindNever, JsonIgnore]
    public Vak? Vak { get; set; }

    [BindNever, JsonIgnore]
    public List<Studiesessie> Studiesessies { get; set; } = [];
}
