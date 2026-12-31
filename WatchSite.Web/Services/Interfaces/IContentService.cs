using WatchSite.Web.Models;

namespace WatchSite.Web.Services.Interfaces;

public interface IContentService
{
    Task<IReadOnlyList<Expert>> GetExpertsAsync(CancellationToken ct);
    Task<IReadOnlyList<BlogPost>> GetBlogPostsAsync(CancellationToken ct);
    Task<IReadOnlyList<Review>> GetReviewsAsync(CancellationToken ct);
    Task<IReadOnlyList<Product>> GetGalleryAsync(CancellationToken ct);
    Task<IReadOnlyList<Slide>> GetSlidesAsync(CancellationToken ct);
    Task<IReadOnlyList<Faq>> GetFaqsAsync(CancellationToken ct);
    Task<IReadOnlyList<Guide>> GetGuidesAsync(CancellationToken ct);
}
