using System.ComponentModel.DataAnnotations;

namespace WatchSite.Web.Models;

public sealed class Guide
{
    public int Id { get; set; }
    public int GroupNumber { get; set; }
    [MaxLength(160)]
    public required string GroupTitle { get; set; }
    [MaxLength(160)]
    public required string Title { get; set; }
    [MaxLength(1500)]
    public required string Body { get; set; }
}
