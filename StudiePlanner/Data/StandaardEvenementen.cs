using StudiePlanner.Models;

namespace StudiePlanner.Data;

/// <summary>De evenementen die elke student van dit studiejaar krijgt, bij de seeding en bij de registratie.</summary>
public static class StandaardEvenementen
{
    public static List<Evenement> VoorGebruiker(string gebruikerId) =>
    [
        Maak(gebruikerId, new DateOnly(2027, 1, 2), "Code Automation Eindwerk · Project"),
        Maak(gebruikerId, new DateOnly(2027, 1, 5), "Projectopdracht Advanced Web Technologies"),
        Maak(gebruikerId, new DateOnly(2027, 1, 17), "Realiseren en verdedigen examenproject")
    ];

    private static Evenement Maak(string gebruikerId, DateOnly datum, string titel) =>
        new() { GebruikerId = gebruikerId, Datum = datum, Titel = titel };
}
