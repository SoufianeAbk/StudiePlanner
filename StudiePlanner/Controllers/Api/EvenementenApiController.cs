using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudiePlanner.Identity;
using StudiePlanner.Models;
using StudiePlanner.Services;

namespace StudiePlanner.Controllers.Api;

[Route("api/evenementen")]
[Tags("Evenementen")]
[Authorize(Roles = Rollen.Student)]
public class EvenementenApiController(IEvenementService evenementService) : ApiControllerBase
{
    /// <summary>Geeft de eigen evenementen, ook de verlopen.</summary>
    [HttpGet]
    public async Task<ActionResult<List<Evenement>>> GetEvenementen() =>
        await evenementService.GetAllAsync(User.GetId());

    /// <summary>Geeft één eigen evenement.</summary>
    [HttpGet("{id}")]
    [ProducesResponseType<Evenement>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Evenement>> GetEvenement(int id)
    {
        var evenement = await evenementService.GetByIdAsync(id, User.GetId());
        return evenement is null ? NotFound() : evenement;
    }

    /// <summary>Voegt een evenement toe.</summary>
    [HttpPost]
    [ProducesResponseType<Evenement>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Evenement>> PostEvenement(Evenement evenement)
    {
        await evenementService.CreateAsync(evenement, User.GetId());
        return CreatedAtAction(nameof(GetEvenement), new { id = evenement.Id }, evenement);
    }

    /// <summary>Wijzigt een eigen evenement.</summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PutEvenement(int id, Evenement evenement) =>
        await evenementService.UpdateAsync(id, evenement, User.GetId()) ? NoContent() : NotFound();

    /// <summary>Verwijdert een eigen evenement.</summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteEvenement(int id) =>
        await evenementService.DeleteAsync(id, User.GetId()) ? NoContent() : NotFound();
}
