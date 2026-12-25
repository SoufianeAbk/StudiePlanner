using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using StudiePlanner.Identity;
using StudiePlanner.Resources;
using StudiePlanner.Services;
using StudiePlanner.ViewModels;

namespace StudiePlanner.Controllers;

/// <summary>Registreren, inloggen, wachtwoord herstellen en het eigen profiel.</summary>
public class AccountController(IAccountService accountService, IStringLocalizer<SharedResource> T) : Controller
{
    private string MailMislukt => T["De e-mail kon niet verstuurd worden. Probeer het later opnieuw."];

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
            TempData["Fout"] = T["Je account is aangemaakt, maar de bevestigingsmail kon niet verstuurd worden. Vraag hieronder een nieuwe aan."].Value;
            return RedirectToAction(nameof(ResendConfirmation));
        }

        TempData["Melding"] = T["Je account is aangemaakt. Bevestig je e-mailadres via de link in de e-mail."].Value;
        return RedirectToAction(nameof(Login));
    }

    public async Task<IActionResult> ConfirmEmail(string gebruikerId, string token)
    {
        if (ModelState.IsValid && (await accountService.ConfirmEmailAsync(gebruikerId, token)).Succeeded)
        {
            TempData["Melding"] = T["Je e-mailadres is bevestigd. Je kan nu inloggen."].Value;
            return RedirectToAction(nameof(Login));
        }

        TempData["Fout"] = T["De bevestigingslink is ongeldig of verlopen. Vraag hieronder een nieuwe aan."].Value;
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

        TempData["Melding"] = T["Als dit adres nog niet bevestigd is, ontvang je een nieuwe bevestigingsmail."].Value;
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

        TempData["Melding"] = T["Als dit adres bij ons bekend is, ontvang je een e-mail om een nieuw wachtwoord te kiezen."].Value;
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

        TempData["Melding"] = T["Je wachtwoord is gewijzigd. Je kan nu inloggen."].Value;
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

        TempData["Melding"] = T["Je profiel is bewaard."].Value;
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

        TempData["Melding"] = T["Je wachtwoord is gewijzigd."].Value;
        return RedirectToAction(nameof(Profiel));
    }
}
