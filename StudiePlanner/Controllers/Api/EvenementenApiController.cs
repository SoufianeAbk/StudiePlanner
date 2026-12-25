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

    /// <summary>Verwijdert een eigen evenement.</summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteEvenement(int id) =>
        await evenementService.DeleteAsync(id, User.GetId()) ? NoContent() : NotFound();
}
