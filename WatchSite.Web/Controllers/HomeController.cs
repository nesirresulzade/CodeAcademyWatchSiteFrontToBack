using Microsoft.AspNetCore.Mvc;

namespace WatchSite.Web.Controllers;

public sealed class HomeController : Controller
{
    [HttpGet("/")]
    [HttpGet("/index.html", Order = 1)]
    public IActionResult Index() => View();

    [HttpGet("/accordion.html")]
    public IActionResult Faq() => View();

    [HttpGet("/tab.html")]
    public IActionResult Guide() => View();
}
