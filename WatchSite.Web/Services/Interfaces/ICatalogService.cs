using WatchSite.Web.Models;
using WatchSite.Web.ViewModels;

namespace WatchSite.Web.Services.Interfaces;

public interface ICatalogService
{
    Task<CatalogViewModel> GetCatalogAsync(CancellationToken ct);
    Task<IReadOnlyList<Product>> GetFeaturedProductsAsync(CancellationToken ct);
    Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken ct);
    Task<IReadOnlyList<Score>> GetScoresAsync(CancellationToken ct);
}
