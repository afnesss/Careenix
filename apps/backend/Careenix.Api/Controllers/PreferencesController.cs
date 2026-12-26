using Careenix.Api.Controllers.Base;
using Careenix.Business.Models;
using Careenix.Business.Services;
using Microsoft.AspNetCore.Mvc;

namespace Careenix.Api.Controllers;

public class PreferencesController(IUserPreferencesService preferencesService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Preferences>> Get()
    {
        var preferences = await preferencesService.GetAsync(UserId!);

        return Ok(preferences);
    }

    [HttpPut]
    public async Task<ActionResult> Update(Preferences request)
    {
        await preferencesService.UpsertAsync(UserId!, request);

        return NoContent();
    }

    [HttpGet("from-cv/{cvId:guid}")]

    public async Task<ActionResult<PreferencesFromCv>> FillFromCv(Guid cvId)
    {
        var preferences = await preferencesService.FillFromCv(UserId!, cvId);

        return Ok(preferences);
    }
}
