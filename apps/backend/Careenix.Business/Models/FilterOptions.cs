using System.ComponentModel.DataAnnotations;

namespace Careenix.Business.Models;

public class ValueCount
{
    [Required]
    public string? Code { get; set; }
    public int Count { get; set; }
}

public class CityOption
{
    [Required]
    public string? Name { get; init; }

    [Required]
    public string? Label { get; init; }
    public string? Country { get; init; }
    public string[] Aliases { get; init; } = [];
    public int VacancyCount { get; init; }
};

public class FilterOptions
{
    public ValueCount[] Technologies { get; set; } = [];
    public ValueCount[] IndustryCodes { get; set; } = [];
    public ValueCount[] CountryCodes { get; set; } = [];

}