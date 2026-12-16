using Microsoft.AspNetCore.Identity;

namespace StudiePlanner.Identity;

/// <summary>Nederlandstalige versie van de foutmeldingen van Identity die een gebruiker te zien kan krijgen.</summary>
public class NederlandseIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError DuplicateUserName(string userName) =>
        Fout(nameof(DuplicateUserName), $"Het e-mailadres '{userName}' is al in gebruik.");

    public override IdentityError InvalidUserName(string? userName) =>
        Fout(nameof(InvalidUserName), $"Het e-mailadres '{userName}' bevat ongeldige tekens.");

    public override IdentityError InvalidToken() =>
        Fout(nameof(InvalidToken), "De link is ongeldig of verlopen.");

    public override IdentityError PasswordMismatch() =>
        Fout(nameof(PasswordMismatch), "Het huidige wachtwoord is onjuist.");

    public override IdentityError PasswordTooShort(int length) =>
        Fout(nameof(PasswordTooShort), $"Het wachtwoord moet minstens {length} tekens bevatten.");

    public override IdentityError PasswordRequiresDigit() =>
        Fout(nameof(PasswordRequiresDigit), "Het wachtwoord moet minstens één cijfer bevatten.");

    public override IdentityError PasswordRequiresLower() =>
        Fout(nameof(PasswordRequiresLower), "Het wachtwoord moet minstens één kleine letter bevatten.");

    public override IdentityError PasswordRequiresUpper() =>
        Fout(nameof(PasswordRequiresUpper), "Het wachtwoord moet minstens één hoofdletter bevatten.");

    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        Fout(nameof(PasswordRequiresNonAlphanumeric), "Het wachtwoord moet minstens één leesteken bevatten.");

    private static IdentityError Fout(string code, string beschrijving) =>
        new() { Code = code, Description = beschrijving };
}
