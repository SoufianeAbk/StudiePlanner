using StudiePlanner.Models;

namespace StudiePlanner.ViewModels;

/// <summary>Opdrachtenlijst met de gekozen filter.</summary>
public class OpdrachtenViewModel
{
    public OpdrachtFilter Filter { get; set; } = new();
    public List<Opdracht> Opdrachten { get; set; } = [];
}
