namespace StudiePlanner.Controllers;

public static class HttpRequestExtensions
{
    /// <summary>Geeft aan of de aanvraag met JavaScript (AJAX) verstuurd is: wwwroot/js/ajax.js voegt deze header toe.</summary>
    public static bool IsAjax(this HttpRequest request) =>
        request.Headers["X-Requested-With"] == "XMLHttpRequest";
}
