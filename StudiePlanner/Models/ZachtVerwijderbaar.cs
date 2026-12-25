using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace StudiePlanner.Models;

/// <summary>
/// Basis voor modellen met soft delete: een verwijderde rij blijft in de databank staan,
/// maar komt in geen enkele query meer voor.
/// </summary>
public abstract class ZachtVerwijderbaar
{
    // Leeg zolang de rij bestaat. Nooit via een formulier (BindNever) of de API (JsonIgnore) in te vullen
    [BindNever, JsonIgnore]
    public DateTime? VerwijderdOp { get; set; }
}
