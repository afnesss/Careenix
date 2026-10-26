using System.ComponentModel.DataAnnotations;

namespace Careenix.Business.Models;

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