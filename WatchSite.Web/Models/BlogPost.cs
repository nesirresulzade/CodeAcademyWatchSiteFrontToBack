using System.ComponentModel.DataAnnotations;

namespace WatchSite.Web.Models;

public sealed class BlogPost
{
    public int Id { get; set; }
    [MaxLength(160)]
    public required string Image { get; set; }
    [MaxLength(160)]
    public required string ImageAlt { get; set; }
    [MaxLength(160)]
    public required string Title { get; set; }
    [MaxLength(1500)]
    public required string Summary { get; set; }
}
