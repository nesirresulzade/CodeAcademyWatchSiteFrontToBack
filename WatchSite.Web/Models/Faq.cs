using System.ComponentModel.DataAnnotations;

namespace WatchSite.Web.Models;

public sealed class Faq
{
    public int Id { get; set; }
    public int GroupNumber { get; set; }
    [MaxLength(160)]
    public required string Question { get; set; }
    [MaxLength(1500)]
    public required string Answer { get; set; }
}
