namespace StudiePlanner.ViewModels;

/// <summary>Aantal afgeronde opdrachten van een vak.</summary>
public class VakVoortgangViewModel
{
    public int VakId { get; set; }
    public string VakNaam { get; set; } = string.Empty;
    public int Afgerond { get; set; }
    public int Totaal { get; set; }
    public int Percentage => Totaal == 0 ? 0 : Afgerond * 100 / Totaal;
}
