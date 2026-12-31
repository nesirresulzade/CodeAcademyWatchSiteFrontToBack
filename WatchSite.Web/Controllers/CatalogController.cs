using Microsoft.AspNetCore.Mvc;
using WatchSite.Web.Services.Interfaces;

namespace WatchSite.Web.Controllers;

public sealed class CatalogController(ICatalogService catalog) : Controller
{
    [HttpGet("/shop-list.html")]
    public IActionResult Shop() => View();

    [HttpGet("/product-list.html")]
    public IActionResult Products() => View();

    [HttpGet("/progress.html")]
    public async Task<IActionResult> Scores(CancellationToken ct) =>
        View(await catalog.GetScoresAsync(ct));
}
