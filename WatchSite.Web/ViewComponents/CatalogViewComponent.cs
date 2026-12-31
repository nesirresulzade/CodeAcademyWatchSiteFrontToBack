using Microsoft.AspNetCore.Mvc;
using WatchSite.Web.Services.Interfaces;

namespace WatchSite.Web.ViewComponents;

public sealed class CatalogViewComponent(ICatalogService service) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(bool featuredOnly = false) =>
        View(await service.GetCatalogAsync(featuredOnly, HttpContext.RequestAborted));
}
