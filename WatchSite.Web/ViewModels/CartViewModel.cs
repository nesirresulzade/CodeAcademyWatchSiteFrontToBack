namespace WatchSite.Web.ViewModels;

public sealed record CartLine(int Id, string Name, decimal Price, int Quantity);

public sealed record CartViewModel(IReadOnlyList<CartLine> Items)
{
    public decimal Total => Items.Sum(x => x.Price * x.Quantity);
    public int Count => Items.Sum(x => x.Quantity);
}
