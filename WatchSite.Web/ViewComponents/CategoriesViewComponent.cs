using Microsoft.AspNetCore.Mvc;
using WatchSite.Web.Services.Interfaces;

namespace WatchSite.Web.ViewComponents;

public sealed class CategoriesViewComponent(ICatalogService service) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync() =>
        View(await service.GetCategoriesAsync(HttpContext.RequestAborted));
}
