using System.ComponentModel.DataAnnotations;

namespace WatchSite.Web.Models;

public sealed class Product
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    [MaxLength(160)]
    public required string Name { get; set; }
    [MaxLength(160)]
    public required string Image { get; set; }
    public decimal Price { get; set; }
    public bool Featured { get; set; }
    public int GalleryOrder { get; set; }
    public Category Category { get; set; } = null!;
}
