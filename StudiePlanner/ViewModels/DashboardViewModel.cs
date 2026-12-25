using StudiePlanner.Models;

namespace StudiePlanner.ViewModels;

/// <summary>Samenvatting van de planning van een student.</summary>
public class DashboardViewModel
{
    public List<Opdracht> TeLaat { get; set; } = [];
    public List<Opdracht> KomendeDeadlines { get; set; } = [];
    public List<Evenement> Evenementen { get; set; } = [];
    public List<VakVoortgangViewModel> Voortgang { get; set; } = [];
    public int StudietijdInMinuten { get; set; }
}
