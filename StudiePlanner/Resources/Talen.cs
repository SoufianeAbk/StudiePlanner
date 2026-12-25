using System.Globalization;

namespace StudiePlanner.Resources;

/// <summary>De talen van de website. Een nieuwe taal toevoegen betekent een regel hier en een nieuw resx-bestand.</summary>
public static class Talen
{
    public const string Standaard = "nl-BE";

    // Cultuur, afkorting in het menu en de naam van de taal in die taal zelf
    public static readonly (string Cultuur, string Afkorting, string Naam)[] Alle =
    [
        ("nl-BE", "NL", "Nederlands"),
        ("en-GB", "EN", "English"),
        ("fr-BE", "FR", "Français")
    ];

    public static readonly CultureInfo[] Cultures = [.. Alle.Select(taal => new CultureInfo(taal.Cultuur))];
}
