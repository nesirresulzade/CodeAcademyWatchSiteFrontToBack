using Microsoft.AspNetCore.Mvc;
using WatchSite.Web.Services.Interfaces;

namespace WatchSite.Web.Controllers;

[ApiController]
[Route("cart")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class CartController(ICartService cart) : ControllerBase
{
    private const string CookieName = "Vaxt.Cart";

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct) =>
        Ok(await cart.GetAsync(Request.Cookies[CookieName], ct));

    [HttpPost]
    public async Task<IActionResult> Change([FromForm] int productId, [FromForm] int delta, CancellationToken ct)
    {
        if (productId <= 0 || delta is not (1 or -1)) return BadRequest();
        try
        {
            var result = await cart.ChangeAsync(Request.Cookies[CookieName], productId, delta, ct);
            if (delta == 1 && !result.Items.Any(x => x.Id == productId)) return NotFound();
            Response.Cookies.Append(CookieName, cart.Encode(result), new CookieOptions
            {
                HttpOnly = true, Secure = Request.IsHttps, SameSite = SameSiteMode.Lax,
                MaxAge = TimeSpan.FromDays(30), Path = "/"
            });
            return Ok(result);
        }
        catch (ArgumentOutOfRangeException)
        {
            return BadRequest();
        }
    }
}
