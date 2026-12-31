using Microsoft.AspNetCore.Mvc;
using WatchSite.Web.Services.Interfaces;

namespace WatchSite.Web.ViewComponents;

public sealed class GalleryViewComponent(IContentService service) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync() =>
        View(await service.GetGalleryAsync(HttpContext.RequestAborted));
}
