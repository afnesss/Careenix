using System.Security.Claims;
using Careenix.Api.Controllers.Base;
using Careenix.Business.Models;
using Careenix.Business.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Careenix.Api.Controllers;

[AllowAnonymous]
public class VacanciesController(IVacancyService vacancyService, IFilterOptionsService filterOptionsService) : ApiControllerBase
{
    [HttpGet("match")]
    public async Task<ActionResult<MatchedVacancy[]>> Get()
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        var response = userId is null
            ? await vacancyService.GetLatestVacancies()
            : await vacancyService.GetBestVacancies(userId);
        return Ok(response);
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