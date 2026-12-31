using Microsoft.AspNetCore.Mvc;
using WatchSite.Web.Services.Interfaces;

namespace WatchSite.Web.ViewComponents;

public sealed class ScoresViewComponent(ICatalogService service) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync() =>
        View(await service.GetScoresAsync(HttpContext.RequestAborted));
}
