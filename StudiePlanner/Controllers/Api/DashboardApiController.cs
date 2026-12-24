using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudiePlanner.Identity;
using StudiePlanner.Services;
using StudiePlanner.ViewModels;

namespace StudiePlanner.Controllers.Api;

[Route("api/dashboard")]
[Tags("Dashboard")]
[Authorize(Roles = Rollen.Student)]
public class DashboardApiController(IDashboardService dashboardService) : ApiControllerBase
{
    /// <summary>Geeft de samenvatting voor het startscherm van de app.</summary>
    [HttpGet]
    public async Task<ActionResult<DashboardViewModel>> GetDashboard() =>
        await dashboardService.GetAsync(User.GetId());
}
