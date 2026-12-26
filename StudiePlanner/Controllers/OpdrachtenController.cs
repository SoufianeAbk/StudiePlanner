using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using StudiePlanner.Identity;
using StudiePlanner.Models;
using StudiePlanner.Resources;
using StudiePlanner.Services;
using StudiePlanner.ViewModels;

namespace StudiePlanner.Controllers;

/// <summary>Webpagina's waarop een student de eigen opdrachten beheert.</summary>
[Authorize(Roles = Rollen.Student)]
public class OpdrachtenController(IOpdrachtService opdrachtService, IVakService vakService, IStringLocalizer<SharedResource> T) : Controller
{
    // Niet in de cache van de browser: dezelfde URL geeft bij AJAX enkel de lijst en anders de hele pagina
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(OpdrachtFilter filter)
    {
        var vakken = await GetVakkenlijstAsync();

        // Een bewaarde filter kan naar een verwijderd vak verwijzen
        if (vakken.All(v => v.Value != filter.VakId.ToString()))
            filter.VakId = null;

        ViewData["Vakken"] = vakken;
        var model = new OpdrachtenViewModel
        {
            Filter = filter,
            Opdrachten = await opdrachtService.GetAllAsync(User.GetId(), filter)
        };

        // Bij AJAX volstaat de bijgewerkte lijst, de rest van de pagina blijft staan
        return Request.IsAjax() ? PartialView("_OpdrachtenLijst", model) : View(model);
    }

    public Task<IActionResult> Details(int id) => ToonOpdrachtAsync(id);

    public async Task<IActionResult> Create(int vakId)
    {
        // Standaard valt de deadline over een week om 23:59
        var opdracht = new Opdracht
        {
            VakId = vakId,
            Deadline = DateTime.Today.AddDays(8).AddMinutes(-1),
            Prioriteit = Prioriteit.Normaal
        };
        return await ToonFormulierAsync(opdracht);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Opdracht opdracht)
    {
        if (!ModelState.IsValid) return await ToonFormulierAsync(opdracht);

        if (!await opdrachtService.CreateAsync(opdracht, User.GetId()))
        {
            ModelState.AddModelError(nameof(Opdracht.VakId), T["Kies een van je eigen vakken."]);
            return await ToonFormulierAsync(opdracht);
        }

        TempData["Melding"] = T["De opdracht is toegevoegd."].Value;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var opdracht = await opdrachtService.GetByIdAsync(id, User.GetId());
        return opdracht is null ? NotFound() : await ToonFormulierAsync(opdracht);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Opdracht opdracht)
    {
        if (!ModelState.IsValid) return await ToonFormulierAsync(opdracht);
        if (!await opdrachtService.UpdateAsync(id, opdracht, User.GetId())) return NotFound();

        TempData["Melding"] = T["De opdracht is gewijzigd."].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Afronden(int id)
    {
        if (!await opdrachtService.UpdateStatusAsync(id, OpdrachtStatus.Afgerond, User.GetId())) return NotFound();

        TempData["Melding"] = T["De opdracht is afgerond."].Value;
        return RedirectToAction(nameof(Index));
    }

    public Task<IActionResult> Delete(int id) => ToonOpdrachtAsync(id);

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!await opdrachtService.DeleteAsync(id, User.GetId())) return NotFound();

        TempData["Melding"] = T["De opdracht is verwijderd."].Value;
        return RedirectToAction(nameof(Index));
    }

    // Toont de opdracht in de view van de huidige actie, of een 404 als de opdracht niet van de student is
    private async Task<IActionResult> ToonOpdrachtAsync(int id)
    {
        var opdracht = await opdrachtService.GetByIdAsync(id, User.GetId());
        return opdracht is null ? NotFound() : View(opdracht);
    }

    private async Task<IActionResult> ToonFormulierAsync(Opdracht opdracht)
    {
        ViewData["Vakken"] = await GetVakkenlijstAsync();
        return View(opdracht);
    }

    private async Task<SelectList> GetVakkenlijstAsync() =>
        new(await vakService.GetAllAsync(User.GetId()), nameof(Vak.Id), nameof(Vak.Naam));
}
