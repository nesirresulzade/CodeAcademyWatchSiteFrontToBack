using Microsoft.AspNetCore.Mvc;

namespace WatchSite.Web.Controllers;

public sealed class HomeController : Controller
{
    public IActionResult Index() => View();

    public IActionResult Faq() => View();

    public IActionResult Guide() => View();
}
