using System.ComponentModel.DataAnnotations;

namespace WatchSite.Web.Models;

public sealed class Score
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    [MaxLength(160)]
    public required string Label { get; set; }
    public int Value { get; set; }
    public Product Product { get; set; } = null!;
}
