using WatchSite.Web.Models;
using WatchSite.Web.ViewModels;

namespace WatchSite.Web.Services.Interfaces;

public interface ICatalogService
{
    Task<CatalogViewModel> GetCatalogAsync(bool featuredOnly, CancellationToken ct);
    Task<IReadOnlyList<Score>> GetScoresAsync(CancellationToken ct);
}
