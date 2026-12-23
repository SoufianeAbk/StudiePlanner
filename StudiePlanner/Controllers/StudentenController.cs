using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudiePlanner.Identity;
using StudiePlanner.Services;

namespace StudiePlanner.Controllers;

/// <summary>Alleen-lezen overzicht van alle studenten voor begeleiders en admins.</summary>
[Authorize(Roles = Rollen.BegeleiderOfAdmin)]
public class StudentenController(IStudentService studentService) : Controller
{
    public async Task<IActionResult> Index(string? zoekterm)
    {
        ViewData["Zoekterm"] = zoekterm;
        return View(await studentService.GetAllAsync(zoekterm));
    }

    public async Task<IActionResult> Details(string id)
    {
        var student = await studentService.GetByIdAsync(id);
        return student is null ? NotFound() : View(student);
    }
}
