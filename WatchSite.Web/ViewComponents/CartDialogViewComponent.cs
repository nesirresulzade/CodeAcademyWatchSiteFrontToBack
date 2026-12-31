using Microsoft.AspNetCore.Mvc;
using WatchSite.Web.Services.Interfaces;

namespace WatchSite.Web.ViewComponents;

public class CartDialogViewComponent : ViewComponent
{
    private readonly ICartService _cart;

    public CartDialogViewComponent(ICartService cart)
    {
        _cart = cart;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var cookie = HttpContext.Request.Cookies["Vaxt.Cart"];
        var cart = await _cart.GetAsync(cookie, HttpContext.RequestAborted);
        return View(cart);
    }
}
