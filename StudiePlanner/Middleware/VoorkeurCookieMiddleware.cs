namespace StudiePlanner.Middleware;

/// <summary>Onthoudt de laatst gebruikte filter en sortering van de opdrachtenlijst in een functionele cookie.</summary>
public class VoorkeurCookieMiddleware(RequestDelegate next)
{
    private const string CookieNaam = "StudiePlanner.OpdrachtFilter";

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path == "/Opdrachten")
            VerwerkVoorkeur(context);

        await next(context);
    }

    private static void VerwerkVoorkeur(HttpContext context)
    {
        if (context.Request.QueryString.HasValue)
        {
            // De gebruiker koos een filter: bewaren voor het volgende bezoek
            context.Response.Cookies.Append(CookieNaam, context.Request.QueryString.Value!, new CookieOptions
            {
                MaxAge = TimeSpan.FromDays(30),
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                IsEssential = true
            });
        }
        else if (context.Request.Cookies[CookieNaam] is { } voorkeur && voorkeur.StartsWith('?'))
        {
            // Geen filter in de URL: de bewaarde filter opnieuw toepassen
            context.Request.QueryString = new QueryString(voorkeur);
        }
    }
}
