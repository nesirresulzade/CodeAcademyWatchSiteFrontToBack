using Microsoft.AspNetCore.Mvc;

namespace WatchSite.Web.ViewComponents;

public sealed class SubscribeViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View();
}
