using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using StudiePlanner.Identity;
using StudiePlanner.Resources;

namespace StudiePlanner.Controllers;

/// <summary>Startpagina, taalkeuze en foutpagina's.</summary>
public class HomeController : Controller
{
    /// <summary>Welkomstpagina voor bezoekers. Wie ingelogd is, gaat meteen naar de eigen startpagina.</summary>
    public IActionResult Index()
    {
        if (User.IsInRole(Rollen.Student)) return RedirectToAction("Index", "Dashboard");
        if (User.IsInRole(Rollen.Begeleider) || User.IsInRole(Rollen.Admin)) return RedirectToAction("Index", "Studenten");

        return View();
    }

    /// <summary>Bewaart de gekozen taal in een cookie en keert terug naar de pagina waar de bezoeker was.</summary>
    [HttpPost]
    public IActionResult SetLanguage(string culture, string? returnUrl)
    {
        // Enkel een taal van de website wordt bewaard
        if (Talen.Alle.Any(taal => taal.Cultuur == culture))
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { MaxAge = TimeSpan.FromDays(365), IsEssential = true, Secure = Request.IsHttps, SameSite = SameSiteMode.Lax });
        }

        // Enkel terugkeren naar een pagina van deze website
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "/");
    }

    /// <summary>Toont een melding bij een foutcode zoals 403 (geen toegang) of 404 (niet gevonden).</summary>
    [IgnoreAntiforgeryToken]
    public IActionResult Fout(int id) => View(id);
}
