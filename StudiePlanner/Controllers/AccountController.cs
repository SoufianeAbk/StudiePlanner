using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudiePlanner.Identity;
using StudiePlanner.Services;
using StudiePlanner.ViewModels;

namespace StudiePlanner.Controllers;

/// <summary>Registreren, inloggen, wachtwoord herstellen en het eigen profiel.</summary>
public class AccountController(IAccountService accountService) : Controller
{
    private const string MailMislukt = "De e-mail kon niet verstuurd worden. Probeer het later opnieuw.";

    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var resultaat = await accountService.RegisterAsync(model);
        if (!resultaat.Succeeded)
        {
            ModelState.AddErrors(resultaat);
            return View(model);
        }

        if (!await accountService.SendConfirmationEmailAsync(model.Email))
        {
            TempData["Fout"] = "Je account is aangemaakt, maar de bevestigingsmail kon niet verstuurd worden. Vraag hieronder een nieuwe aan.";
            return RedirectToAction(nameof(ResendConfirmation));
        }

        TempData["Melding"] = "Je account is aangemaakt. Bevestig je e-mailadres via de link in de e-mail.";
        return RedirectToAction(nameof(Login));
    }

    public async Task<IActionResult> ConfirmEmail(string gebruikerId, string token)
    {
        if (ModelState.IsValid && (await accountService.ConfirmEmailAsync(gebruikerId, token)).Succeeded)
        {
            TempData["Melding"] = "Je e-mailadres is bevestigd. Je kan nu inloggen.";
            return RedirectToAction(nameof(Login));
        }

        TempData["Fout"] = "De bevestigingslink is ongeldig of verlopen. Vraag hieronder een nieuwe aan.";
        return RedirectToAction(nameof(ResendConfirmation));
    }

    public IActionResult ResendConfirmation() => View();

    [HttpPost]
    public async Task<IActionResult> ResendConfirmation(EmailViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        if (!await accountService.SendConfirmationEmailAsync(model.Email))
        {
            ModelState.AddModelError(string.Empty, MailMislukt);
            return View(model);
        }

        TempData["Melding"] = "Als dit adres nog niet bevestigd is, ontvang je een nieuwe bevestigingsmail.";
        return RedirectToAction(nameof(Login));
    }

    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(model);

        var fout = await accountService.LoginAsync(model);
        if (fout is not null)
        {
            ModelState.AddModelError(string.Empty, fout);
            return View(model);
        }

        // Enkel terugkeren naar een pagina van deze website
        return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl) : RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await accountService.LogoutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult ForgotPassword() => View();

    [HttpPost]
    public async Task<IActionResult> ForgotPassword(EmailViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        if (!await accountService.SendPasswordResetEmailAsync(model.Email))
        {
            ModelState.AddModelError(string.Empty, MailMislukt);
            return View(model);
        }

        TempData["Melding"] = "Als dit adres bij ons bekend is, ontvang je een e-mail om een nieuw wachtwoord te kiezen.";
        return RedirectToAction(nameof(Login));
    }

    public IActionResult ResetPassword(string gebruikerId, string token) =>
        ModelState.IsValid
            ? View(new ResetPasswordViewModel { GebruikerId = gebruikerId, Token = token })
            : NotFound();

    [HttpPost]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var resultaat = await accountService.ResetPasswordAsync(model);
        if (!resultaat.Succeeded)
        {
            ModelState.AddErrors(resultaat);
            return View(model);
        }

        TempData["Melding"] = "Je wachtwoord is gewijzigd. Je kan nu inloggen.";
        return RedirectToAction(nameof(Login));
    }

    [Authorize]
    public async Task<IActionResult> Profiel() => View(await accountService.GetProfielAsync(User.GetId()));

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Profiel(ProfielViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var resultaat = await accountService.UpdateProfielAsync(User.GetId(), model);
        if (!resultaat.Succeeded)
        {
            ModelState.AddErrors(resultaat);
            return View(model);
        }

        TempData["Melding"] = "Je profiel is bewaard.";
        return RedirectToAction(nameof(Profiel));
    }

    [Authorize]
    public IActionResult ChangePassword() => View();

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var resultaat = await accountService.ChangePasswordAsync(User.GetId(), model);
        if (!resultaat.Succeeded)
        {
            ModelState.AddErrors(resultaat);
            return View(model);
        }

        TempData["Melding"] = "Je wachtwoord is gewijzigd.";
        return RedirectToAction(nameof(Profiel));
    }
}
