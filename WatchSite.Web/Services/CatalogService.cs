using Microsoft.EntityFrameworkCore;
using WatchSite.Web.Data;
using WatchSite.Web.Services.Interfaces;
using WatchSite.Web.Models;
using WatchSite.Web.ViewModels;

namespace WatchSite.Web.Services;

public sealed class CatalogService(WatchDbContext db) : ICatalogService
{
    public async Task<CatalogViewModel> GetCatalogAsync(CancellationToken ct) =>
        new CatalogViewModel(
            await GetCategoriesAsync(ct),
            await db.Products.AsNoTracking().Include(x => x.Category)
                .OrderBy(x => x.Id).ToListAsync(ct));

    public async Task<IReadOnlyList<Product>> GetFeaturedProductsAsync(CancellationToken ct) =>
        await db.Products.AsNoTracking().Include(x => x.Category)
            .Where(x => x.Featured).OrderBy(x => x.Id).ToListAsync(ct);

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken ct) =>
        await db.Categories.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct);

    public async Task<IReadOnlyList<Score>> GetScoresAsync(CancellationToken ct) =>
        await db.Scores.AsNoTracking().Include(x => x.Product).OrderBy(x => x.Id).ToListAsync(ct);
}
