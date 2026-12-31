using Microsoft.AspNetCore.Mvc;

namespace WatchSite.Web.ViewComponents;

public sealed class CartDialogViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View();
}
