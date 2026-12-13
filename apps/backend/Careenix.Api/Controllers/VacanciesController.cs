using Careenix.Api.Controllers.Base;
using Careenix.Business.Models;
using Careenix.Business.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Careenix.Api.Controllers;

[AllowAnonymous]
public class VacanciesController(IVacancyService vacancyService, IFilterOptionsService filterOptionsService) : ApiControllerBase
{
    [HttpGet("match")]
    public async Task<ActionResult<MatchedVacancy[]>> Get()
    {
        var response = UserId is null
            ? await vacancyService.GetLatestVacancies()
            : await vacancyService.GetBestVacancies(UserId);
        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MatchedVacancy>> GetById(Guid id)
    {
        var vacancy = await vacancyService.GetVacancy(id);
        return vacancy is null ? NotFound() : Ok(vacancy);
    }

    [HttpGet("cities")]
    public async Task<ActionResult<CityOption[]>> GetCities(
        [FromQuery] string? lang
    )
    {
        var response = await filterOptionsService.GetCityOptions(lang);
        return Ok(response);
    }

    [HttpGet("filters")]
    public async Task<ActionResult<CityOption[]>> GetFilterOptions()
    {
        var response = await filterOptionsService.GetFilterOptions();
        return Ok(response);
    }

}