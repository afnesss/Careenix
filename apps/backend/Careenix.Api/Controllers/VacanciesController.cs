using System.Security.Claims;
using Careenix.Api.Controllers.Base;
using Careenix.Business.Models;
using Careenix.Business.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Careenix.Api.Controllers;

public class VacanciesController(IVacancyService vacancyService) : ApiControllerBase
{
    [HttpGet("match")]
    public async Task<ActionResult<MatchedVacancy>> Get()
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        var response = await vacancyService.GetBestVacanciesAsync(userId);
        return Ok(response);
    }
}