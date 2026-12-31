using WatchSite.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace WatchSite.Web.ViewComponents;

public sealed class PageTitleViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(string id, string heading, string description) =>
        View(new PageTitleViewModel(id, heading, description));
}
