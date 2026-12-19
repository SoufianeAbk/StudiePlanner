using Microsoft.AspNetCore.Mvc;

namespace StudiePlanner.Controllers;

/// <summary>Startpagina en foutpagina's.</summary>
public class HomeController : Controller
{
    public IActionResult Index() => View();

    /// <summary>Toont een melding bij een foutcode zoals 403 (geen toegang) of 404 (niet gevonden).</summary>
    [IgnoreAntiforgeryToken]
    public IActionResult Fout(int id) => View(id);
}
