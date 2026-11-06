using System.Security.Claims;
using Careenix.Api.Controllers.Base;
using Careenix.Business.Models;
using Careenix.Business.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Careenix.Api.Controllers;

public class CvController(ICvService cvService) : ApiControllerBase
{
    [HttpPut]
    public async Task<ActionResult> Update(CvModel cvModel)
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        var result = await cvService.UpsertAsync(userId!, cvModel);

        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<CvModel>> Get()
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        var result = await cvService.GetAsync(userId!);
        if (result is null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [HttpGet("base")]
    public async Task<ActionResult<BaseCvSummary[]>> GetBaseList()
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        var result = await cvService.GetBaseListAsync(userId!);
        return Ok(result);
    }

    [HttpGet("optimized")]
    public async Task<ActionResult<OptimizedCvSummary[]>> GetOptimizedList()
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        var result = await cvService.GetOptimizedListAsync(userId!);
        return Ok(result);
    }

    [HttpDelete]
    public async Task<ActionResult> Delete()
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        await cvService.DeleteAsync(userId!);
        return NoContent();
    }
}