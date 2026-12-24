using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudiePlanner.Identity;
using StudiePlanner.Services;
using StudiePlanner.ViewModels;

namespace StudiePlanner.Controllers.Api;

[Route("api/studenten")]
[Tags("Studenten")]
[Authorize(Roles = Rollen.BegeleiderOfAdmin)]
public class StudentenApiController(IStudentService studentService) : ApiControllerBase
{
    /// <summary>Geeft alle studenten, eventueel gefilterd op naam.</summary>
    [HttpGet]
    public async Task<ActionResult<List<StudentViewModel>>> GetStudenten(string? zoekterm) =>
        await studentService.GetAllAsync(zoekterm);

    /// <summary>Geeft de volledige planning van één student.</summary>
    [HttpGet("{id}")]
    [ProducesResponseType<StudentDetailViewModel>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudentDetailViewModel>> GetStudent(string id)
    {
        var student = await studentService.GetByIdAsync(id);
        return student is null ? NotFound() : student;
    }
}
