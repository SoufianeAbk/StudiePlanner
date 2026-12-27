using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using StudiePlanner.Identity;
using StudiePlanner.Models;
using StudiePlanner.Resources;
using StudiePlanner.Services;

namespace StudiePlanner.Controllers;

/// <summary>Webpagina's waarop een student de eigen evenementen toevoegt, wijzigt en verwijdert. Het overzicht staat op het dashboard.</summary>
[Authorize(Roles = Rollen.Student)]
public class EvenementenController(IEvenementService evenementService, IStringLocalizer<SharedResource> T) : Controller
{
    public IActionResult Create() => View(new Evenement { Datum = DateOnly.FromDateTime(DateTime.Today) });

    [HttpPost]
    public async Task<IActionResult> Create(Evenement evenement)
    {
        if (!ModelState.IsValid) return View(evenement);

        await evenementService.CreateAsync(evenement, User.GetId());
        TempData["Melding"] = T["Het evenement is toegevoegd."].Value;
        return RedirectToAction("Index", "Dashboard");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var evenement = await evenementService.GetByIdAsync(id, User.GetId());
        return evenement is null ? NotFound() : View(evenement);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Evenement evenement)
    {
        if (!ModelState.IsValid) return View(evenement);
        if (!await evenementService.UpdateAsync(id, evenement, User.GetId())) return NotFound();

        TempData["Melding"] = T["Het evenement is gewijzigd."].Value;
        return RedirectToAction("Index", "Dashboard");
    }

    // Verwijderen gebeurt met een bevestigingsvenster op het dashboard, dus er is geen aparte bevestigingspagina
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await evenementService.DeleteAsync(id, User.GetId())) return NotFound();

        // Bij AJAX volstaat het bijgewerkte overzicht van de evenementen
        if (Request.IsAjax()) return PartialView("_Evenementen", await evenementService.GetAllAsync(User.GetId()));

        TempData["Melding"] = T["Het evenement is verwijderd."].Value;
        return RedirectToAction("Index", "Dashboard");
    }
}
