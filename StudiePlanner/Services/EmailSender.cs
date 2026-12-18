using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace StudiePlanner.Services;

/// <summary>Verstuurt e-mails via SMTP.</summary>
public class EmailSender(
    IOptions<EmailInstellingen> options,
    IHostEnvironment omgeving,
    ILogger<EmailSender> logger) : IEmailSender
{
    private readonly EmailInstellingen instellingen = options.Value;

    public async Task SendEmailAsync(string aan, string onderwerp, string inhoud)
    {
        // Zonder SMTP-server komt de e-mail tijdens de ontwikkeling in het logboek terecht
        if (omgeving.IsDevelopment() && string.IsNullOrEmpty(instellingen.Host))
        {
            logger.LogWarning("Geen SMTP-server ingesteld. E-mail aan {Aan}: {Inhoud}", aan, WebUtility.HtmlDecode(inhoud));
            return;
        }

        using var bericht = new MailMessage(instellingen.Afzender, aan, onderwerp, inhoud) { IsBodyHtml = true };
        using var client = new SmtpClient(instellingen.Host, instellingen.Poort)
        {
            EnableSsl = instellingen.Ssl,
            Credentials = new NetworkCredential(instellingen.Gebruikersnaam, instellingen.Wachtwoord)
        };

        await client.SendMailAsync(bericht);
        logger.LogInformation("E-mail '{Onderwerp}' verstuurd naar {Aan}", onderwerp, aan);
    }
}
