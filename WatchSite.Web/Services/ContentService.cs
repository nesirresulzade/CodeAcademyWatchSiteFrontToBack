using Microsoft.EntityFrameworkCore;
using WatchSite.Web.Data;
using WatchSite.Web.Services.Interfaces;
using WatchSite.Web.Models;
using WatchSite.Web.ViewModels;

namespace WatchSite.Web.Services;

public sealed class ContentService(WatchDbContext db) : IContentService
{
    public async Task<HomeViewModel> GetHomeAsync(CancellationToken ct) =>
        new HomeViewModel(
            await db.Experts.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct),
            await db.BlogPosts.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct),
            await db.Reviews.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct),
            await db.Products.AsNoTracking().Where(x => x.GalleryOrder > 0)
                .OrderBy(x => x.GalleryOrder).ToListAsync(ct));

    public async Task<IReadOnlyList<Slide>> GetSlidesAsync(CancellationToken ct) =>
        await db.Slides.AsNoTracking().Include(x => x.Category).OrderBy(x => x.Id).ToListAsync(ct);

    public async Task<IReadOnlyList<Faq>> GetFaqsAsync(CancellationToken ct) =>
        await db.Faqs.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct);

    public async Task<IReadOnlyList<Guide>> GetGuidesAsync(CancellationToken ct) =>
        await db.Guides.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct);
}
