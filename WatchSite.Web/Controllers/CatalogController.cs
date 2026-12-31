using Microsoft.AspNetCore.Mvc;

namespace WatchSite.Web.Controllers;

public sealed class CatalogController : Controller
{
    [HttpGet]
    public IActionResult Shop() => View();

    [HttpGet]
    public IActionResult Products() => View();

    [HttpGet]
    public IActionResult Scores() => View();
}
