using Microsoft.AspNetCore.Mvc;

namespace WatchSite.Web.ViewComponents;

public sealed class HeaderViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View();
}
