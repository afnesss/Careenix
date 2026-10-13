using System.Security.Claims;
using Careenix.Api.Controllers.Base;
using Careenix.Business.Models;
using Careenix.Business.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Careenix.Api.Controllers;

public class PreferencesController(IUserPreferencesService preferencesService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Preferences>> Get()
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }
        var preferences = await preferencesService.GetAsync(userId);

        return Ok(preferences);
    }

    [HttpPut]
    public async Task<ActionResult> Update(Preferences request)
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }
        await preferencesService.UpsertAsync(userId, request);

        return NoContent();
    }
}
