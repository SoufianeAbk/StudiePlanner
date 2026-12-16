using System.ComponentModel.DataAnnotations;

namespace StudiePlanner.Models;

/// <summary>Dringendheid van een opdracht, berekend op basis van de status en de deadline.</summary>
public enum Urgentie
{
    [Display(Name = "Op schema")]
    OpSchema,
    Dringend,
    [Display(Name = "Te laat")]
    TeLaat,
    Afgerond
}
