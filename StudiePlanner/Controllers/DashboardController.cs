using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudiePlanner.Identity;
using StudiePlanner.Services;

namespace StudiePlanner.Controllers;

/// <summary>Startscherm van een student.</summary>
[Authorize(Roles = Rollen.Student)]
public class DashboardController(IDashboardService dashboardService, IEvenementService evenementService) : Controller
{
    public async Task<IActionResult> Index() => View(await dashboardService.GetAsync(User.GetId()));

    [HttpPost]
    public async Task<IActionResult> VerwijderEvenement(int id)
    {
        if (!await evenementService.DeleteAsync(id, User.GetId())) return NotFound();

        TempData["Melding"] = "Het evenement is verwijderd.";
        return RedirectToAction(nameof(Index));
    }
}
