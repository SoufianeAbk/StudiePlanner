using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudiePlanner.Identity;
using StudiePlanner.Models;
using StudiePlanner.Services;

namespace StudiePlanner.Controllers.Api;

[Route("api/vakken")]
[Tags("Vakken")]
[Authorize(Roles = Rollen.Student)]
public class VakkenApiController(IVakService vakService) : ApiControllerBase
{
    /// <summary>Geeft alle eigen vakken.</summary>
    [HttpGet]
    public async Task<ActionResult<List<Vak>>> GetVakken() =>
        await vakService.GetAllAsync(User.GetId());

    /// <summary>Geeft één eigen vak.</summary>
    [HttpGet("{id}")]
    [ProducesResponseType<Vak>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Vak>> GetVak(int id)
    {
        var vak = await vakService.GetByIdAsync(id, User.GetId());
        return vak is null ? NotFound() : vak;
    }

    /// <summary>Voegt een vak toe.</summary>
    [HttpPost]
    [ProducesResponseType<Vak>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Vak>> PostVak(Vak vak)
    {
        await vakService.CreateAsync(vak, User.GetId());
        return CreatedAtAction(nameof(GetVak), new { id = vak.Id }, vak);
    }

    /// <summary>Wijzigt een eigen vak.</summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PutVak(int id, Vak vak) =>
        await vakService.UpdateAsync(id, vak, User.GetId()) ? NoContent() : NotFound();

    /// <summary>Verwijdert een eigen vak met alle opdrachten en studiesessies.</summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteVak(int id) =>
        await vakService.DeleteAsync(id, User.GetId()) ? NoContent() : NotFound();
}
