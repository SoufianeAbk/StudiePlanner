using System.ComponentModel.DataAnnotations;

namespace StudiePlanner.Models;

/// <summary>Voortgang van een opdracht, gekozen door de student.</summary>
public enum OpdrachtStatus
{
    [Display(Name = "Nog te starten")]
    NogTeStarten,
    Bezig,
    Afgerond
}
