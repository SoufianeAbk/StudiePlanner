using System.ComponentModel.DataAnnotations;
using StudiePlanner.Models;

namespace StudiePlanner.ViewModels;

/// <summary>Filter en sortering van de opdrachtenlijst.</summary>
public class OpdrachtFilter
{
    [Display(Name = "Vak")]
    public int? VakId { get; set; }

    [Display(Name = "Status")]
    public OpdrachtStatus? Status { get; set; }

    [Display(Name = "Sortering op deadline")]
    public bool Aflopend { get; set; }
}
