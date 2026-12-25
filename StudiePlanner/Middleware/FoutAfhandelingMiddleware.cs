using Microsoft.Extensions.Localization;
using StudiePlanner.Resources;

namespace StudiePlanner.Middleware;

/// <summary>Vangt elke onverwachte fout op, logt ze en toont de gebruiker een duidelijke melding.</summary>
public class FoutAfhandelingMiddleware(
    RequestDelegate next,
    IWebHostEnvironment omgeving,
    ILogger<FoutAfhandelingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context, IStringLocalizer<SharedResource> T)
    {
        try
        {
            await next(context);
        }
        catch (Exception fout) when (!context.Response.HasStarted)
        {
            logger.LogError(fout, "Onverwachte fout bij {Methode} {Pad}", context.Request.Method, context.Request.Path);

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            if (context.Request.Path.StartsWithSegments("/api"))
            {
                await Results.Problem(T["Er is een onverwachte fout opgetreden. Probeer het later opnieuw."].Value).ExecuteAsync(context);
            }
            else
            {
                // Een statische pagina werkt ook als de databank of een view de oorzaak van de fout is
                context.Response.ContentType = "text/html; charset=utf-8";
                await context.Response.SendFileAsync(omgeving.WebRootFileProvider.GetFileInfo("fout.html"));
            }
        }
    }
}
