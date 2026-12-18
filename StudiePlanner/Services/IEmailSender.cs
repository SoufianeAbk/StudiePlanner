namespace StudiePlanner.Services;

/// <summary>Verstuurt e-mails naar gebruikers.</summary>
public interface IEmailSender
{
    Task SendEmailAsync(string aan, string onderwerp, string inhoud);
}
