using Microsoft.AspNetCore.Mvc;
using WatchSite.Web.Services.Interfaces;

namespace WatchSite.Web.Controllers;

public sealed class HomeController(IContentService content) : Controller
{
    [HttpGet("/")]
    [HttpGet("/index.html", Order = 1)]
    public IActionResult Index() => View();

    [HttpGet("/accordion.html")]
    public async Task<IActionResult> Faq(CancellationToken ct) =>
        View(await content.GetFaqsAsync(ct));

    [HttpGet("/tab.html")]
    public async Task<IActionResult> Guide(CancellationToken ct) =>
        View(await content.GetGuidesAsync(ct));
}
