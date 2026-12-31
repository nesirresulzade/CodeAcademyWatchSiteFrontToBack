using Microsoft.AspNetCore.Mvc;

namespace WatchSite.Web.Controllers;

public sealed class CatalogController : Controller
{
    [HttpGet("/shop-list.html")]
    public IActionResult Shop() => View();

    [HttpGet("/product-list.html")]
    public IActionResult Products() => View();

    [HttpGet("/progress.html")]
    public IActionResult Scores() => View();
}
