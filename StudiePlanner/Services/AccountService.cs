using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using StudiePlanner.Data;
using StudiePlanner.Identity;
using StudiePlanner.Models;
using StudiePlanner.Resources;
using StudiePlanner.ViewModels;

namespace StudiePlanner.Services;

public class AccountService(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IEmailSender emailSender,
    LinkGenerator linkGenerator,
    IHttpContextAccessor httpContextAccessor,
    IStringLocalizer<SharedResource> T,
    ILogger<AccountService> logger) : IAccountService
{
    public async Task<IdentityResult> RegisterAsync(RegisterViewModel model)
    {
        var gebruiker = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            Voornaam = model.Voornaam,
            Achternaam = model.Achternaam,
            Opleiding = model.Opleiding,
            Studiejaar = model.Studiejaar
        };

        var resultaat = await userManager.CreateAsync(gebruiker, model.Wachtwoord);
        if (!resultaat.Succeeded) return resultaat;

        logger.LogInformation("Nieuw account geregistreerd voor {Email}", model.Email);

        // Elke nieuwe gebruiker krijgt automatisch de rol Student en de evenementen van dit studiejaar
        var rolResultaat = await userManager.AddToRoleAsync(gebruiker, Rollen.Student);
        if (!rolResultaat.Succeeded) return rolResultaat;

        context.Evenementen.AddRange(StandaardEvenementen.VoorGebruiker(gebruiker.Id));
        await context.SaveChangesAsync();
        return rolResultaat;
    }

    public async Task<bool> SendConfirmationEmailAsync(string email)
    {
        var gebruiker = await userManager.FindByEmailAsync(email);

        // Een onbekend of al bevestigd adres verklappen we niet aan de bezoeker
        if (gebruiker is null || gebruiker.EmailConfirmed) return true;

        var token = await userManager.GenerateEmailConfirmationTokenAsync(gebruiker);
        return await SendLinkAsync(gebruiker, "ConfirmEmail", token,
            T["Bevestig je e-mailadres"], T["Klik op de link om je e-mailadres te bevestigen"]);
    }

    public async Task<IdentityResult> ConfirmEmailAsync(string gebruikerId, string token)
    {
        var gebruiker = await userManager.FindByIdAsync(gebruikerId);
        return gebruiker is null
            ? IdentityResult.Failed(userManager.ErrorDescriber.InvalidToken())
            : await userManager.ConfirmEmailAsync(gebruiker, token);
    }

    public async Task<(ApplicationUser? Gebruiker, string? Fout)> CheckLoginAsync(LoginViewModel model)
    {
        var gebruiker = await userManager.FindByEmailAsync(model.Email);
        var resultaat = gebruiker is null
            ? SignInResult.Failed
            : await signInManager.CheckPasswordSignInAsync(gebruiker, model.Wachtwoord, lockoutOnFailure: true);

        if (!resultaat.Succeeded)
        {
            logger.LogWarning("Login geweigerd voor {Email}: {Reden}", model.Email, resultaat);

            var fout = resultaat switch
            {
                { IsLockedOut: true } => T["Dit account is geblokkeerd. Probeer het later opnieuw of contacteer een beheerder."],
                { IsNotAllowed: true } => T["Bevestig eerst je e-mailadres via de link in de bevestigingsmail."],
                _ => T["Het e-mailadres of wachtwoord is onjuist."]
            };
            return (null, fout.Value);
        }

        gebruiker!.LaatsteLogin = DateTime.Now;
        await userManager.UpdateAsync(gebruiker);
        logger.LogInformation("Login geslaagd voor {Email}", model.Email);
        return (gebruiker, null);
    }

    public async Task<string?> LoginAsync(LoginViewModel model)
    {
        var (gebruiker, fout) = await CheckLoginAsync(model);
        if (gebruiker is not null)
            await signInManager.SignInAsync(gebruiker, model.IngelogdBlijven);

        return fout;
    }

    public async Task LogoutAsync() => await signInManager.SignOutAsync();

    public async Task<bool> SendPasswordResetEmailAsync(string email)
    {
        var gebruiker = await userManager.FindByEmailAsync(email);

        // Een onbekend adres verklappen we niet aan de bezoeker
        if (gebruiker is null) return true;

        var token = await userManager.GeneratePasswordResetTokenAsync(gebruiker);
        return await SendLinkAsync(gebruiker, "ResetPassword", token,
            T["Kies een nieuw wachtwoord"], T["Klik op de link om een nieuw wachtwoord te kiezen"]);
    }

    public async Task<IdentityResult> ResetPasswordAsync(ResetPasswordViewModel model)
    {
        var gebruiker = await userManager.FindByIdAsync(model.GebruikerId);
        return gebruiker is null
            ? IdentityResult.Failed(userManager.ErrorDescriber.InvalidToken())
            : await userManager.ResetPasswordAsync(gebruiker, model.Token, model.NieuwWachtwoord);
    }

    public async Task<IdentityResult> ChangePasswordAsync(string gebruikerId, ChangePasswordViewModel model)
    {
        var gebruiker = await GetGebruikerAsync(gebruikerId);
        var resultaat = await userManager.ChangePasswordAsync(gebruiker, model.HuidigWachtwoord, model.NieuwWachtwoord);

        // Een nieuw wachtwoord maakt de oude cookie ongeldig, dus vernieuwen we die
        if (resultaat.Succeeded)
            await signInManager.RefreshSignInAsync(gebruiker);

        return resultaat;
    }

    public async Task<ProfielViewModel> GetProfielAsync(string gebruikerId)
    {
        var gebruiker = await GetGebruikerAsync(gebruikerId);
        return new ProfielViewModel
        {
            Voornaam = gebruiker.Voornaam,
            Achternaam = gebruiker.Achternaam,
            Opleiding = gebruiker.Opleiding,
            Studiejaar = gebruiker.Studiejaar
        };
    }

    public async Task<IdentityResult> UpdateProfielAsync(string gebruikerId, ProfielViewModel model)
    {
        var gebruiker = await GetGebruikerAsync(gebruikerId);
        gebruiker.Voornaam = model.Voornaam;
        gebruiker.Achternaam = model.Achternaam;
        gebruiker.Opleiding = model.Opleiding;
        gebruiker.Studiejaar = model.Studiejaar;

        var resultaat = await userManager.UpdateAsync(gebruiker);
        logger.LogInformation("Profiel van {Email} gewijzigd: {Resultaat}", gebruiker.Email, resultaat);
        return resultaat;
    }

    // De id komt uit de cookie of het token van een ingelogde gebruiker, dus de gebruiker bestaat altijd
    private async Task<ApplicationUser> GetGebruikerAsync(string id) =>
        (await userManager.FindByIdAsync(id))!;

    // Stuurt een e-mail met een link naar een actie van de AccountController
    private async Task<bool> SendLinkAsync(
        ApplicationUser gebruiker, string actie, string token, string onderwerp, string uitleg)
    {
        var link = linkGenerator.GetUriByAction(
            httpContextAccessor.HttpContext!, actie, "Account", new { gebruikerId = gebruiker.Id, token });

        var begroeting = T["Dag {0},", WebUtility.HtmlEncode(gebruiker.Voornaam)];
        var inhoud = $"""
            <p>{begroeting}</p>
            <p>{uitleg}: <a href="{WebUtility.HtmlEncode(link)}">{onderwerp}</a></p>
            """;

        try
        {
            await emailSender.SendEmailAsync(gebruiker.Email!, onderwerp, inhoud);
            return true;
        }
        catch (Exception fout)
        {
            logger.LogError(fout, "E-mail naar {Email} kon niet verstuurd worden", gebruiker.Email);
            return false;
        }
    }
}
