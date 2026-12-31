using System.ComponentModel.DataAnnotations;

namespace WatchSite.Web.Models;

public sealed class Review
{
    public int Id { get; set; }
    [MaxLength(1500)]
    public required string Comment { get; set; }
    [MaxLength(160)]
    public required string Author { get; set; }
}
