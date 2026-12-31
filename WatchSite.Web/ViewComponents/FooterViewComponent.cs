using Microsoft.AspNetCore.Mvc;

namespace WatchSite.Web.ViewComponents;

public sealed class FooterViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View();
}
