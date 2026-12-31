using System.ComponentModel.DataAnnotations;

namespace WatchSite.Web.Models;

public sealed class Category
{
    public int Id { get; set; }
    [MaxLength(160)]
    public required string Image { get; set; }
    [MaxLength(160)]
    public required string Name { get; set; }
}
