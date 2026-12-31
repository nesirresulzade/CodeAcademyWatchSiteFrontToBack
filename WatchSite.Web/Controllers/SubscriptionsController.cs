using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using WatchSite.Web.Services.Interfaces;

namespace WatchSite.Web.Controllers;

[ApiController]
[Route("subscriptions")]
public sealed class SubscriptionsController(ISubscriptionService subscriptions) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Subscribe(
        [FromForm, Required, EmailAddress, StringLength(254)] string email, CancellationToken ct)
    {
        await subscriptions.SubscribeAsync(email, ct);
        return NoContent();
    }
}
