using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudiePlanner.Identity;
using StudiePlanner.Services;
using StudiePlanner.ViewModels;

namespace StudiePlanner.Controllers.Api;

[Route("api/auth")]
[Tags("Auth")]
public class AuthApiController(IAccountService accountService, ITokenService tokenService) : ApiControllerBase
{
    /// <summary>Maakt een account met de rol Student aan en verstuurt de bevestigingsmail.</summary>
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        var resultaat = await accountService.RegisterAsync(model);
        if (!resultaat.Succeeded)
        {
            ModelState.AddErrors(resultaat);
            return ValidationProblem(ModelState);
        }

        // Lukt de mail niet, dan kan de gebruiker op de website een nieuwe aanvragen
        await accountService.SendConfirmationEmailAsync(model.Email);
        return Created();
    }

    /// <summary>Geeft een JWT terug als het wachtwoord klopt, het e-mailadres bevestigd is en het account niet geblokkeerd is.</summary>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType<TokenViewModel>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenViewModel>> Login(LoginViewModel model)
    {
        var (gebruiker, fout) = await accountService.CheckLoginAsync(model);
        return gebruiker is null
            ? Problem(fout, statusCode: StatusCodes.Status401Unauthorized)
            : await tokenService.CreateTokenAsync(gebruiker);
    }

    /// <summary>Geeft het profiel van de ingelogde gebruiker.</summary>
    [HttpGet("me")]
    public async Task<ActionResult<ProfielViewModel>> GetProfiel() =>
        await accountService.GetProfielAsync(User.GetId());

    /// <summary>Wijzigt het profiel van de ingelogde gebruiker.</summary>
    [HttpPut("me")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PutProfiel(ProfielViewModel model)
    {
        var resultaat = await accountService.UpdateProfielAsync(User.GetId(), model);
        if (resultaat.Succeeded) return NoContent();

        ModelState.AddErrors(resultaat);
        return ValidationProblem(ModelState);
    }
}
