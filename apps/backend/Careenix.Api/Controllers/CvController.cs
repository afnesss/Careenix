using System.Security.Claims;
using Careenix.Api.Controllers.Base;
using Careenix.Api.DTO.Cv;
using Careenix.Business.Errors;
using Careenix.Business.Exceptions;
using Careenix.Business.Models;
using Careenix.Business.Services;
using Careenix.Data.ValueObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Careenix.Api.Controllers;

public class CvController(
    ICvService cvService,
    ICvTextExtractor textExtractor,
    ICvParser cvParser) : ApiControllerBase
{
    private const long MaxFileSize = 5 * 1024 * 1024;
    private const string DefaultTemplateId = "classic";

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CvResponse>> Get(Guid id)
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        var result = await cvService.GetAsync(userId!, id);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<CvResponse>> Create(CvModel cvModel)
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        var result = await cvService.CreateAsync(userId!, cvModel);

        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CvResponse>> Update(Guid id, CvModel cvModel)
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        var result = await cvService.UpdateAsync(userId!, id, cvModel);
        return Ok(result);
    }

    [HttpPatch("{id:guid}")]
    public async Task<ActionResult> Rename(Guid id, RenameCvRequest request)
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        await cvService.RenameAsync(userId!, id, request.Name);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        await cvService.DeleteAsync(userId!, id);
        return NoContent();
    }

    [HttpPost("{id:guid}/duplicate")]
    public async Task<ActionResult<CvResponse>> Duplicate(Guid id, [FromQuery] string language)
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        var result = await cvService.DuplicateAsync(userId!, id, language);

        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [HttpPost("{id:guid}/set-as-base")]
    public async Task<ActionResult> SetAsBase(Guid id)
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        await cvService.SetAsBaseAsync(userId!, id);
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

    [HttpPost("import")]
    [Consumes("multipart/form-data")]
    //asp net pro kazdy request vytvori CancellationTokenSource a jeho token da do HttpContext.RequestAborted a v CancellationToken ct bude toto
    public async Task<ActionResult<CvResponse>> ImportCv([FromForm] CreateCvRequest request, CancellationToken ct)
    {
        if (request.File!.Length > MaxFileSize)
        {
            throw new HandledException(ErrorCodes.Cv.FileTooLarge);
        }
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        using var stream = request.File!.OpenReadStream();
        CvParseResult parsed = await cvParser.ParseAsync(textExtractor.Extract(stream), ct);

        var cvName = string.IsNullOrWhiteSpace(request.Name)
            ? Path.GetFileNameWithoutExtension(request.File!.FileName)
            : request.Name;

        var result = await cvService.CreateAsync(userId!, new CvModel
        {
            Name = cvName,
            Personal = parsed.Personal,
            Content = parsed.Content,
            TemplateId = DefaultTemplateId
        });

        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }
}
