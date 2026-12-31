using Microsoft.AspNetCore.Mvc;

namespace WatchSite.Web.ViewComponents;

public sealed class AboutViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View();
}
