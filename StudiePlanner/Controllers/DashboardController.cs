using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudiePlanner.Identity;
using StudiePlanner.Services;

namespace StudiePlanner.Controllers;

/// <summary>Startscherm van een student.</summary>
[Authorize(Roles = Rollen.Student)]
public class DashboardController(IDashboardService dashboardService) : Controller
{
    public async Task<IActionResult> Index() => View(await dashboardService.GetAsync(User.GetId()));
}
