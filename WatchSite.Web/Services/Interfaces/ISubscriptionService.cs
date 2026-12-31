namespace WatchSite.Web.Services.Interfaces;

public interface ISubscriptionService
{
    Task SubscribeAsync(string email, CancellationToken ct);
}
