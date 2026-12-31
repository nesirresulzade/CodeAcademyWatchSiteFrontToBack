using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using WatchSite.Web.Data;
using WatchSite.Web.Services.Interfaces;
using WatchSite.Web.ViewModels;

namespace WatchSite.Web.Services;

public sealed class CartService(WatchDbContext db, IDataProtectionProvider provider) : ICartService
{
    private readonly IDataProtector _protector = provider.CreateProtector("Vaxt.Cart.v1");

    public string Encode(CartViewModel cart) =>
        _protector.Protect(JsonSerializer.Serialize(cart.Items.ToDictionary(x => x.Id, x => x.Quantity)));

    private Dictionary<int, int> Decode(string? cookie)
    {
        if (string.IsNullOrEmpty(cookie)) return [];
        try
        {
            return JsonSerializer.Deserialize<Dictionary<int, int>>(_protector.Unprotect(cookie)) ?? [];
        }
        catch (CryptographicException)
        {
            return [];
        }
    }

    public Task<CartViewModel> GetAsync(string? cookie, CancellationToken ct) =>
        PriceAsync(Decode(cookie), ct);

    public Task<CartViewModel> ChangeAsync(string? cookie, int productId, int delta, CancellationToken ct)
    {
        var quantities = Decode(cookie);
        var next = quantities.GetValueOrDefault(productId) + delta;
        if (next > 99 || (next == 1 && quantities.Count >= 50 && !quantities.ContainsKey(productId)))
            throw new ArgumentOutOfRangeException(nameof(productId));

        if (next <= 0) quantities.Remove(productId);
        else quantities[productId] = next;
        return PriceAsync(quantities, ct);
    }

    private async Task<CartViewModel> PriceAsync(Dictionary<int, int> quantities, CancellationToken ct)
    {
        if (quantities.Count == 0) return new CartViewModel([]);
        var ids = quantities.Keys.ToArray();
        var products = await db.Products.AsNoTracking().Where(x => ids.Contains(x.Id))
            .OrderBy(x => x.Id).Select(x => new { x.Id, x.Name, x.Price }).ToListAsync(ct);
        return new CartViewModel(products.Select(x =>
            new CartLine(x.Id, x.Name, x.Price, quantities[x.Id])).ToList());
    }
}
