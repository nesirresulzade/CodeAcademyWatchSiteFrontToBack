using Microsoft.EntityFrameworkCore;
using WatchSite.Web.Data;
using WatchSite.Web.Services.Interfaces;
using WatchSite.Web.Models;
using WatchSite.Web.ViewModels;

namespace WatchSite.Web.Services;

public sealed class CatalogService(WatchDbContext db) : ICatalogService
{
    public async Task<CatalogViewModel> GetCatalogAsync(bool featuredOnly, CancellationToken ct) =>
        new CatalogViewModel(
            await db.Categories.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct),
            await db.Products.AsNoTracking().Include(x => x.Category)
                .Where(x => !featuredOnly || x.Featured).OrderBy(x => x.Id).ToListAsync(ct),
            featuredOnly);

    public async Task<IReadOnlyList<Score>> GetScoresAsync(CancellationToken ct) =>
        await db.Scores.AsNoTracking().Include(x => x.Product).OrderBy(x => x.Id).ToListAsync(ct);
}
