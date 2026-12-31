using System.ComponentModel.DataAnnotations;

namespace WatchSite.Web.Models;

public sealed class Expert
{
    public int Id { get; set; }
    [MaxLength(160)]
    public required string Name { get; set; }
    [MaxLength(160)]
    public required string Specialty { get; set; }
}
