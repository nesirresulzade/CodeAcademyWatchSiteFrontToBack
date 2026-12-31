using WatchSite.Web.Models;
using WatchSite.Web.ViewModels;

namespace WatchSite.Web.Services.Interfaces;

public interface IContentService
{
    Task<HomeViewModel> GetHomeAsync(CancellationToken ct);
    Task<IReadOnlyList<Slide>> GetSlidesAsync(CancellationToken ct);
    Task<IReadOnlyList<Faq>> GetFaqsAsync(CancellationToken ct);
    Task<IReadOnlyList<Guide>> GetGuidesAsync(CancellationToken ct);
}
