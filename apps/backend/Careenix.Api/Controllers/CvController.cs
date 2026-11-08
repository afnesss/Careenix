using System.Security.Claims;
using Careenix.Api.Controllers.Base;
using Careenix.Business.Models;
using Careenix.Business.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Careenix.Api.Controllers;

public class CvController(ICvService cvService) : ApiControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CvModel>> Get(Guid id)
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        var result = await cvService.GetAsync(userId!, id);
        if (result is null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<CvModel>> Create(CvModel cvModel)
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        var result = await cvService.CreateAsync(userId!, cvModel);

        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CvModel>> Update(Guid id, CvModel cvModel)
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        var result = await cvService.UpdateAsync(userId!, id, cvModel);
        if (result is null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        var deleted = await cvService.DeleteAsync(userId!, id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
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
}
