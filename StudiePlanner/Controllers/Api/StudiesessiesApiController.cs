using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using StudiePlanner.Identity;
using StudiePlanner.Models;
using StudiePlanner.Resources;
using StudiePlanner.Services;

namespace StudiePlanner.Controllers.Api;

[Route("api/studiesessies")]
[Tags("Studiesessies")]
[Authorize(Roles = Rollen.Student)]
public class StudiesessiesApiController(IStudiesessieService studiesessieService, IStringLocalizer<SharedResource> T) : ApiControllerBase
{
    /// <summary>Geeft de eigen studiesessies, eventueel gefilterd op opdracht.</summary>
    [HttpGet]
    public async Task<ActionResult<List<Studiesessie>>> GetStudiesessies(int? opdrachtId) =>
        await studiesessieService.GetAllAsync(User.GetId(), opdrachtId);

    /// <summary>Geeft één eigen studiesessie.</summary>
    [HttpGet("{id}")]
    [ProducesResponseType<Studiesessie>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Studiesessie>> GetStudiesessie(int id)
    {
        var sessie = await studiesessieService.GetByIdAsync(id, User.GetId());
        return sessie is null ? NotFound() : sessie;
    }

    /// <summary>Logt studietijd voor een eigen opdracht.</summary>
    [HttpPost]
    [ProducesResponseType<Studiesessie>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Studiesessie>> PostStudiesessie(Studiesessie sessie)
    {
        if (!await studiesessieService.CreateAsync(sessie, User.GetId()))
        {
            ModelState.AddModelError(nameof(Studiesessie.OpdrachtId), T["Kies een van je eigen opdrachten."]);
            return ValidationProblem(ModelState);
        }

        return CreatedAtAction(nameof(GetStudiesessie), new { id = sessie.Id }, sessie);
    }

    /// <summary>Wijzigt een eigen studiesessie.</summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PutStudiesessie(int id, Studiesessie sessie) =>
        await studiesessieService.UpdateAsync(id, sessie, User.GetId()) ? NoContent() : NotFound();

    /// <summary>Verwijdert een eigen studiesessie.</summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteStudiesessie(int id) =>
        await studiesessieService.DeleteAsync(id, User.GetId()) ? NoContent() : NotFound();
}
