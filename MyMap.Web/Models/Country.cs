using System.ComponentModel.DataAnnotations;

namespace MyMap.Web.Models;

public class Country
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(3)]
    public string Code { get; set; } = string.Empty;

    public ICollection<UserCountry> UserCountries { get; set; }
        = new List<UserCountry>();
}