using System.ComponentModel.DataAnnotations;

namespace StudiePlanner.Models;

/// <summary>Belang van een opdracht, gekozen door de student.</summary>
public enum Prioriteit
{
    [Display(Name = "Laag")]
    Laag,
    [Display(Name = "Normaal")]
    Normaal,
    [Display(Name = "Hoog")]
    Hoog
}
