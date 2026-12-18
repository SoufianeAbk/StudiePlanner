using StudiePlanner.Models;

namespace StudiePlanner.ViewModels;

/// <summary>Volledige planning van één student, alleen om te raadplegen.</summary>
public class StudentDetailViewModel
{
    public StudentViewModel Student { get; set; } = new();
    public List<Vak> Vakken { get; set; } = [];
    public List<Opdracht> Opdrachten { get; set; } = [];
    public List<Studiesessie> Studiesessies { get; set; } = [];
}
