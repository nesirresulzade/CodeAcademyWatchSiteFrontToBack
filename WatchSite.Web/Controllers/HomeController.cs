using Microsoft.AspNetCore.Mvc;

namespace WatchSite.Web.Controllers;

public sealed class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();

    [HttpGet]
    public IActionResult Faq() => View();

    [HttpGet]
    public IActionResult Guide() => View();
}
