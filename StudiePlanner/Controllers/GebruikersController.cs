using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudiePlanner.Identity;
using StudiePlanner.Services;

namespace StudiePlanner.Controllers;

/// <summary>Gebruikersbeheer: rollen toekennen en gebruikers blokkeren of deblokkeren.</summary>
[Authorize(Roles = Rollen.Admin)]
public class GebruikersController(IGebruikerService gebruikerService) : Controller
{
    public async Task<IActionResult> Index() => View(await gebruikerService.GetAllAsync());

    public async Task<IActionResult> Edit(string id)
    {
        if (id == User.GetId()) return WeigerEigenAccount();

        var gebruiker = await gebruikerService.GetByIdAsync(id);
        return gebruiker is null ? NotFound() : View(gebruiker);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(string id, List<string> rollen)
    {
        if (id == User.GetId()) return WeigerEigenAccount();
        if (!await gebruikerService.UpdateRollenAsync(id, rollen)) return NotFound();

        TempData["Melding"] = "De rollen zijn gewijzigd.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Blokkeren(string id, bool geblokkeerd)
    {
        if (id == User.GetId()) return WeigerEigenAccount();
        if (!await gebruikerService.UpdateBlokkeringAsync(id, geblokkeerd)) return NotFound();

        TempData["Melding"] = geblokkeerd ? "De gebruiker is geblokkeerd." : "De gebruiker is gedeblokkeerd.";
        return RedirectToAction(nameof(Index));
    }

    // Zo blijft er altijd minstens één actieve Admin over
    private RedirectToActionResult WeigerEigenAccount()
    {
        TempData["Fout"] = "Je kan je eigen account niet aanpassen.";
        return RedirectToAction(nameof(Index));
    }
}
