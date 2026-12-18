using System.ComponentModel.DataAnnotations;
using StudiePlanner.Models;

namespace StudiePlanner.ViewModels;

/// <summary>Nieuwe status van een opdracht.</summary>
public class StatusViewModel
{
    [Required(ErrorMessage = Foutmelding.Verplicht)]
    public OpdrachtStatus? Status { get; set; }
}
