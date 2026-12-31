using System.ComponentModel.DataAnnotations;

namespace WatchSite.Web.Models;

public sealed class Slide
{
    public int Id { get; set; }
    [MaxLength(160)]
    public required string Label { get; set; }
    [MaxLength(160)]
    public required string Heading { get; set; }
    [MaxLength(160)]
    public required string Accent { get; set; }
    [MaxLength(160)]
    public required string Ending { get; set; }
    [MaxLength(1500)]
    public required string Description { get; set; }
    [MaxLength(160)]
    public required string LinkText { get; set; }
    public int? CategoryId { get; set; }
    public Category? Category { get; set; } = null!;
}
