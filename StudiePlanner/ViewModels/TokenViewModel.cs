namespace StudiePlanner.ViewModels;

/// <summary>Antwoord op een geslaagde login in de API.</summary>
public class TokenViewModel
{
    public string Token { get; set; } = string.Empty;
    public DateTime VervaltOp { get; set; }
    public List<string> Rollen { get; set; } = [];
}
