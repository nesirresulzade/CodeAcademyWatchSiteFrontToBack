using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using WatchSite.Web.Services.Interfaces;

namespace WatchSite.Web.Controllers;

public class SubscriptionsController : Controller
{
    private readonly ISubscriptionService _subscriptions;

    public SubscriptionsController(ISubscriptionService subscriptions)
    {
        _subscriptions = subscriptions;
    }

    public async Task<IActionResult> Subscribe(string email)
    {
        if (Request.Method != "POST")
            return RedirectToAction("Index", "Home");

        if (string.IsNullOrWhiteSpace(email) || email.Length > 254 || !new EmailAddressAttribute().IsValid(email))
        {
            TempData["SubscribeMessage"] = "Düzgün e-poçt ünvanı daxil edin.";
        }
        else
        {
            await _subscriptions.SubscribeAsync(email, HttpContext.RequestAborted);
            TempData["SubscribeMessage"] = "Abunəliyiniz təsdiqləndi.";
        }

        return RedirectToAction("Index", "Home", null, "subscribe");
    }
}
