namespace StudiePlanner.Services;

/// <summary>
/// Instellingen van de SMTP-server. Gebruikersnaam en wachtwoord staan nooit in de broncode,
/// maar in User Secrets (ontwikkeling) of omgevingsvariabelen (productie).
/// </summary>
public class EmailInstellingen
{
    public string Host { get; set; } = string.Empty;
    public int Poort { get; set; } = 587;
    public bool Ssl { get; set; } = true;
    public string Afzender { get; set; } = string.Empty;
    public string Gebruikersnaam { get; set; } = string.Empty;
    public string Wachtwoord { get; set; } = string.Empty;
}
