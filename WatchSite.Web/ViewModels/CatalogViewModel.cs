using WatchSite.Web.Models;

namespace WatchSite.Web.ViewModels;

public sealed record CatalogViewModel(IReadOnlyList<Category> Categories, IReadOnlyList<Product> Products, bool FeaturedOnly);
