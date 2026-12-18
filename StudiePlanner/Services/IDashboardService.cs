using StudiePlanner.ViewModels;

namespace StudiePlanner.Services;

/// <summary>Stelt de samenvatting voor het startscherm van een student samen.</summary>
public interface IDashboardService
{
    Task<DashboardViewModel> GetAsync(string gebruikerId);
}
