using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace StudiePlanner.Identity;

public static class IdentityExtensions
{
    /// <summary>Geeft de id van de ingelogde gebruiker, zowel met een cookie als met een JWT.</summary>
    public static string GetId(this ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.NameIdentifier)!;

    /// <summary>Zet de fouten van Identity om naar foutmeldingen bovenaan het formulier.</summary>
    public static void AddErrors(this ModelStateDictionary modelState, IdentityResult resultaat)
    {
        foreach (var fout in resultaat.Errors)
            modelState.AddModelError(string.Empty, fout.Description);
    }
}
