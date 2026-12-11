using System.ComponentModel.DataAnnotations;

namespace CityInfo.API.Models;

public class CityForCreationDto
{
    [Required(ErrorMessage = "You must provide a name value.")]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "You must provide a country value.")]
    [MaxLength(60)]
    public string Country { get; set; } = string.Empty;

    [Required(ErrorMessage = "You must provide a continent value.")]
    [AllowedValues("Africa", "Asia", "Europe", "North America", "South America", "Oceania")]
    [MaxLength(20)]
    public string Continent { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Description { get; set; }
}
