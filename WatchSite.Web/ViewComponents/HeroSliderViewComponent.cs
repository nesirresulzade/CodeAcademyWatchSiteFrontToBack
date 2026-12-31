using Microsoft.AspNetCore.Mvc;
using WatchSite.Web.Services.Interfaces;

namespace WatchSite.Web.ViewComponents;

public sealed class HeroSliderViewComponent(IContentService service) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync() =>
        View(await service.GetSlidesAsync(HttpContext.RequestAborted));
}
