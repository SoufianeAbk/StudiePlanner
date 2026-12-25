using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using StudiePlanner.Identity;
using StudiePlanner.Models;
using StudiePlanner.Resources;
using StudiePlanner.Services;

namespace StudiePlanner.Controllers;

/// <summary>Webpagina's waarop een student de eigen vakken beheert.</summary>
[Authorize(Roles = Rollen.Student)]
public class VakkenController(IVakService vakService, IStringLocalizer<SharedResource> T) : Controller
{
    public async Task<IActionResult> Index() => View(await vakService.GetAllAsync(User.GetId()));

    public Task<IActionResult> Details(int id) => ToonVakAsync(id);

    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(Vak vak)
    {
        if (!ModelState.IsValid) return View(vak);

        await vakService.CreateAsync(vak, User.GetId());
        TempData["Melding"] = T["Het vak is toegevoegd."].Value;
        return RedirectToAction(nameof(Index));
    }

    public Task<IActionResult> Edit(int id) => ToonVakAsync(id);

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Vak vak)
    {
        if (!ModelState.IsValid) return View(vak);
        if (!await vakService.UpdateAsync(id, vak, User.GetId())) return NotFound();

        TempData["Melding"] = T["Het vak is gewijzigd."].Value;
        return RedirectToAction(nameof(Index));
    }

    public Task<IActionResult> Delete(int id) => ToonVakAsync(id);

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!await vakService.DeleteAsync(id, User.GetId())) return NotFound();

        TempData["Melding"] = T["Het vak is verwijderd."].Value;
        return RedirectToAction(nameof(Index));
    }

    // Toont het vak in de view van de huidige actie, of een 404 als het vak niet van de student is
    private async Task<IActionResult> ToonVakAsync(int id)
    {
        var vak = await vakService.GetByIdAsync(id, User.GetId());
        return vak is null ? NotFound() : View(vak);
    }
}
