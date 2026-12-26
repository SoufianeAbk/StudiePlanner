using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using StudiePlanner.Identity;
using StudiePlanner.Resources;
using StudiePlanner.Services;

namespace StudiePlanner.Controllers;

/// <summary>Startscherm van een student.</summary>
[Authorize(Roles = Rollen.Student)]
public class DashboardController(IDashboardService dashboardService, IEvenementService evenementService, IStringLocalizer<SharedResource> T) : Controller
{
    public async Task<IActionResult> Index() => View(await dashboardService.GetAsync(User.GetId()));

    [HttpPost]
    public async Task<IActionResult> VerwijderEvenement(int id)
    {
        if (!await evenementService.DeleteAsync(id, User.GetId())) return NotFound();

        // Bij AJAX volstaat het bijgewerkte overzicht van de evenementen
        if (Request.IsAjax()) return PartialView("_Evenementen", await evenementService.GetAllAsync(User.GetId()));

        TempData["Melding"] = T["Het evenement is verwijderd."].Value;
        return RedirectToAction(nameof(Index));
    }
}
