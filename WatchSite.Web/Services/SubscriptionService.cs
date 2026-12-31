using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WatchSite.Web.Data;
using WatchSite.Web.Services.Interfaces;
using WatchSite.Web.Models;

namespace WatchSite.Web.Services;

public sealed class SubscriptionService(WatchDbContext db) : ISubscriptionService
{
    public async Task SubscribeAsync(string email, CancellationToken ct)
    {
        db.Subscriptions.Add(new Subscription
        {
            Email = email.Trim().ToLowerInvariant(),
            CreatedUtc = DateTimeOffset.UtcNow
        });

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            // A repeated subscription has the same public result, including concurrent requests.
        }
    }
}
