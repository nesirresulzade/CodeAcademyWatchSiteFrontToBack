using System.ComponentModel.DataAnnotations;

namespace WatchSite.Web.Models;

public sealed class Subscription
{
    public int Id { get; set; }
    [MaxLength(254)]
    public required string Email { get; set; }
    public DateTimeOffset CreatedUtc { get; set; }
}
