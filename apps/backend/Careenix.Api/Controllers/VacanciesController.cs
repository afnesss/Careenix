using Careenix.Api.Controllers.Base;
using Careenix.Business.Models;
using Careenix.Business.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Careenix.Api.Controllers;

public class VacanciesController(IVacancyService vacancyService, IFilterOptionsService filterOptionsService) : ApiControllerBase
{
    [AllowAnonymous]
    [HttpGet("match")]
    public async Task<ActionResult<VacancyPage>> Get([FromQuery] int page = 1)
    {
        page = Math.Max(page, 1);
        var response = User.Identity?.IsAuthenticated != true
            ? await vacancyService.GetLatestVacancies(page)
            : await vacancyService.GetBestVacancies(page);
        return Ok(response);
    }


    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MatchedVacancy>> GetById(Guid id)
    {
        var vacancy = await vacancyService.GetVacancy(id);
        return vacancy is null ? NotFound() : Ok(vacancy);
    }

    [AllowAnonymous]
    [HttpGet("cities")]
    public async Task<ActionResult<CityOption[]>> GetCities(
        [FromQuery] string? lang
    )
    {
        var response = await filterOptionsService.GetCityOptions(lang);
        return Ok(response);
    }

    [AllowAnonymous]
    [HttpGet("filters")]
    public async Task<ActionResult<CityOption[]>> GetFilterOptions()
    {
        var response = await filterOptionsService.GetFilterOptions();
        return Ok(response);
    }

}