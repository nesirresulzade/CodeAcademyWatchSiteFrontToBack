using Microsoft.AspNetCore.Mvc;

namespace WatchSite.Web.Controllers;

public sealed class CatalogController : Controller
{
    public IActionResult Shop() => View();

    public IActionResult Products() => View();

    public IActionResult Scores() => View();
}
