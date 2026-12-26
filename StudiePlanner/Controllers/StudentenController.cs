using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudiePlanner.Identity;
using StudiePlanner.Services;

namespace StudiePlanner.Controllers;

/// <summary>Alleen-lezen overzicht van alle studenten voor begeleiders en admins.</summary>
[Authorize(Roles = Rollen.BegeleiderOfAdmin)]
public class StudentenController(IStudentService studentService) : Controller
{
    // Niet in de cache van de browser: dezelfde URL geeft bij AJAX enkel de tabel en anders de hele pagina
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(string? zoekterm)
    {
        ViewData["Zoekterm"] = zoekterm;
        var studenten = await studentService.GetAllAsync(zoekterm);

        // Bij AJAX volstaat de bijgewerkte tabel, de rest van de pagina blijft staan
        return Request.IsAjax() ? PartialView("_StudentenTabel", studenten) : View(studenten);
    }

    public async Task<IActionResult> Details(string id)
    {
        var student = await studentService.GetByIdAsync(id);
        return student is null ? NotFound() : View(student);
    }
}
