using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using StudiePlanner.Resources;

namespace StudiePlanner.Identity;

/// <summary>Vertaalde versie van de foutmeldingen van Identity die een gebruiker te zien kan krijgen.</summary>
public class VertaaldeIdentityErrorDescriber(IStringLocalizer<SharedResource> T) : IdentityErrorDescriber
{
    public override IdentityError DuplicateUserName(string userName) =>
        Fout(nameof(DuplicateUserName), T["Het e-mailadres '{0}' is al in gebruik.", userName]);

    public override IdentityError InvalidUserName(string? userName) =>
        Fout(nameof(InvalidUserName), T["Het e-mailadres '{0}' bevat ongeldige tekens.", userName ?? string.Empty]);

    public override IdentityError InvalidToken() =>
        Fout(nameof(InvalidToken), T["De link is ongeldig of verlopen."]);

    public override IdentityError PasswordMismatch() =>
        Fout(nameof(PasswordMismatch), T["Het huidige wachtwoord is onjuist."]);

    public override IdentityError PasswordTooShort(int length) =>
        Fout(nameof(PasswordTooShort), T["Het wachtwoord moet minstens {0} tekens bevatten.", length]);

    public override IdentityError PasswordRequiresDigit() =>
        Fout(nameof(PasswordRequiresDigit), T["Het wachtwoord moet minstens één cijfer bevatten."]);

    public override IdentityError PasswordRequiresLower() =>
        Fout(nameof(PasswordRequiresLower), T["Het wachtwoord moet minstens één kleine letter bevatten."]);

    public override IdentityError PasswordRequiresUpper() =>
        Fout(nameof(PasswordRequiresUpper), T["Het wachtwoord moet minstens één hoofdletter bevatten."]);

    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        Fout(nameof(PasswordRequiresNonAlphanumeric), T["Het wachtwoord moet minstens één leesteken bevatten."]);

    private static IdentityError Fout(string code, string beschrijving) =>
        new() { Code = code, Description = beschrijving };
}
