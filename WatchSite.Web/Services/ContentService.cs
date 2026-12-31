using Microsoft.EntityFrameworkCore;
using WatchSite.Web.Data;
using WatchSite.Web.Services.Interfaces;
using WatchSite.Web.Models;

namespace WatchSite.Web.Services;

public sealed class ContentService(WatchDbContext db) : IContentService
{
    public async Task<IReadOnlyList<Expert>> GetExpertsAsync(CancellationToken ct) =>
        await db.Experts.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct);

    public async Task<IReadOnlyList<BlogPost>> GetBlogPostsAsync(CancellationToken ct) =>
        await db.BlogPosts.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct);

    public async Task<IReadOnlyList<Review>> GetReviewsAsync(CancellationToken ct) =>
        await db.Reviews.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct);

    public async Task<IReadOnlyList<Product>> GetGalleryAsync(CancellationToken ct) =>
        await db.Products.AsNoTracking().Where(x => x.GalleryOrder > 0)
            .OrderBy(x => x.GalleryOrder).ToListAsync(ct);

    public async Task<IReadOnlyList<Slide>> GetSlidesAsync(CancellationToken ct) =>
        await db.Slides.AsNoTracking().Include(x => x.Category).OrderBy(x => x.Id).ToListAsync(ct);

    public async Task<IReadOnlyList<Faq>> GetFaqsAsync(CancellationToken ct) =>
        await db.Faqs.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct);

    public async Task<IReadOnlyList<Guide>> GetGuidesAsync(CancellationToken ct) =>
        await db.Guides.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct);
}
