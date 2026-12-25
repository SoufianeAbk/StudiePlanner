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

/// <summary>Webpagina's waarop een student de eigen studietijd logt.</summary>
[Authorize(Roles = Rollen.Student)]
public class StudiesessiesController(IStudiesessieService studiesessieService, IOpdrachtService opdrachtService, IStringLocalizer<SharedResource> T) : Controller
{
    public async Task<IActionResult> Index() => View(await studiesessieService.GetAllAsync(User.GetId()));

    public async Task<IActionResult> Create(int opdrachtId) =>
        await ToonFormulierAsync(new Studiesessie
        {
            OpdrachtId = opdrachtId,
            Datum = DateOnly.FromDateTime(DateTime.Today),
            DuurInMinuten = 60
        });

    [HttpPost]
    public async Task<IActionResult> Create(Studiesessie sessie)
    {
        if (!ModelState.IsValid) return await ToonFormulierAsync(sessie);

        if (!await studiesessieService.CreateAsync(sessie, User.GetId()))
        {
            ModelState.AddModelError(nameof(Studiesessie.OpdrachtId), T["Kies een van je eigen opdrachten."]);
            return await ToonFormulierAsync(sessie);
        }

        TempData["Melding"] = T["De studiesessie is toegevoegd."].Value;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var sessie = await studiesessieService.GetByIdAsync(id, User.GetId());
        return sessie is null ? NotFound() : await ToonFormulierAsync(sessie);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Studiesessie sessie)
    {
        if (!ModelState.IsValid) return await ToonFormulierAsync(sessie);
        if (!await studiesessieService.UpdateAsync(id, sessie, User.GetId())) return NotFound();

        TempData["Melding"] = T["De studiesessie is gewijzigd."].Value;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var sessie = await studiesessieService.GetByIdAsync(id, User.GetId());
        return sessie is null ? NotFound() : View(sessie);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!await studiesessieService.DeleteAsync(id, User.GetId())) return NotFound();

        TempData["Melding"] = T["De studiesessie is verwijderd."].Value;
        return RedirectToAction(nameof(Index));
    }

    // Toont het formulier met de eigen opdrachten, gegroepeerd per vak
    private async Task<IActionResult> ToonFormulierAsync(Studiesessie sessie)
    {
        var opdrachten = await opdrachtService.GetAllAsync(User.GetId(), new OpdrachtFilter());
        ViewData["Opdrachten"] = new SelectList(
            opdrachten, nameof(Opdracht.Id), nameof(Opdracht.Titel), sessie.OpdrachtId, nameof(Opdracht.VakNaam));
        return View(sessie);
    }
}
