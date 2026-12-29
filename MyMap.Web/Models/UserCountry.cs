using System.ComponentModel.DataAnnotations;

namespace MyMap.Web.Models;

public class UserCountry
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;

    [Required]
    public string Status { get; set; } = "Dream";

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    public DateTime? VisitedAt { get; set; }
}