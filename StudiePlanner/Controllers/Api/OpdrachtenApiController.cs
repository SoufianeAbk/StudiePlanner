using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using StudiePlanner.Identity;
using StudiePlanner.Models;
using StudiePlanner.Resources;
using StudiePlanner.Services;
using StudiePlanner.ViewModels;

namespace StudiePlanner.Controllers.Api;

[Route("api/opdrachten")]
[Tags("Opdrachten")]
[Authorize(Roles = Rollen.Student)]
public class OpdrachtenApiController(IOpdrachtService opdrachtService, IStringLocalizer<SharedResource> T) : ApiControllerBase
{
    /// <summary>Geeft de eigen opdrachten, eventueel gefilterd op vak en status.</summary>
    [HttpGet]
    public async Task<ActionResult<List<Opdracht>>> GetOpdrachten([FromQuery] OpdrachtFilter filter) =>
        await opdrachtService.GetAllAsync(User.GetId(), filter);

    /// <summary>Geeft één eigen opdracht.</summary>
    [HttpGet("{id}")]
    [ProducesResponseType<Opdracht>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Opdracht>> GetOpdracht(int id)
    {
        var opdracht = await opdrachtService.GetByIdAsync(id, User.GetId());
        return opdracht is null ? NotFound() : opdracht;
    }

    /// <summary>Voegt een opdracht toe aan een eigen vak.</summary>
    [HttpPost]
    [ProducesResponseType<Opdracht>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Opdracht>> PostOpdracht(Opdracht opdracht)
    {
        if (!await opdrachtService.CreateAsync(opdracht, User.GetId()))
        {
            ModelState.AddModelError(nameof(Opdracht.VakId), T["Kies een van je eigen vakken."]);
            return ValidationProblem(ModelState);
        }

        return CreatedAtAction(nameof(GetOpdracht), new { id = opdracht.Id }, opdracht);
    }

    /// <summary>Wijzigt een eigen opdracht.</summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PutOpdracht(int id, Opdracht opdracht) =>
        await opdrachtService.UpdateAsync(id, opdracht, User.GetId()) ? NoContent() : NotFound();

    /// <summary>Wijzigt enkel de status van een eigen opdracht.</summary>
    [HttpPatch("{id}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PatchStatus(int id, StatusViewModel model) =>
        await opdrachtService.UpdateStatusAsync(id, model.Status!.Value, User.GetId()) ? NoContent() : NotFound();

    /// <summary>Verwijdert een eigen opdracht met alle studiesessies.</summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteOpdracht(int id) =>
        await opdrachtService.DeleteAsync(id, User.GetId()) ? NoContent() : NotFound();
}
