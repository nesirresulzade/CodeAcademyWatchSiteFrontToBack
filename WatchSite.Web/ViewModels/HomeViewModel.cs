using WatchSite.Web.Models;

namespace WatchSite.Web.ViewModels;

public sealed record HomeViewModel(
    IReadOnlyList<Expert> Experts,
    IReadOnlyList<BlogPost> Posts,
    IReadOnlyList<Review> Reviews,
    IReadOnlyList<Product> Gallery);
