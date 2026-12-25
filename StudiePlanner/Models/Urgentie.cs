using System.ComponentModel.DataAnnotations;

namespace StudiePlanner.Models;

/// <summary>Dringendheid van een opdracht, berekend op basis van de status en de deadline.</summary>
public enum Urgentie
{
    [Display(Name = "Op schema")]
    OpSchema,
    [Display(Name = "Dringend")]
    Dringend,
    [Display(Name = "Te laat")]
    TeLaat,
    [Display(Name = "Afgerond")]
    Afgerond
}
