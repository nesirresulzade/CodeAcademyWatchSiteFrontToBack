using Microsoft.AspNetCore.Mvc;
using WatchSite.Web.Services.Interfaces;

namespace WatchSite.Web.Controllers;

public class CartController : Controller
{
    private readonly ICartService _cart;

    public CartController(ICartService cart)
    {
        _cart = cart;
    }

    public async Task<IActionResult> Change(int id, int quantity, string returnUrl)
    {
        if (Request.Method != "POST" || id <= 0 || (quantity != 1 && quantity != -1))
            return RedirectToAction("Index", "Home");

        try
        {
            var cookie = Request.Cookies["Vaxt.Cart"];
            var cart = await _cart.ChangeAsync(cookie, id, quantity, HttpContext.RequestAborted);

            Response.Cookies.Append("Vaxt.Cart", _cart.Encode(cart), new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                MaxAge = TimeSpan.FromDays(30),
                Path = "/"
            });

            TempData["OpenCart"] = true;
        }
        catch (ArgumentOutOfRangeException)
        {
            TempData["CartError"] = "Səbətdəki məhsul sayı limitə çatıb.";
        }

        if (Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }
}
