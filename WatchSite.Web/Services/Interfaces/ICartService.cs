using WatchSite.Web.ViewModels;

namespace WatchSite.Web.Services.Interfaces;

public interface ICartService
{
    Task<CartViewModel> GetAsync(string? cookie, CancellationToken ct);
    Task<CartViewModel> ChangeAsync(string? cookie, int productId, int delta, CancellationToken ct);
    string Encode(CartViewModel cart);
}
