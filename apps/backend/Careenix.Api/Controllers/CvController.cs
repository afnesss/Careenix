using Careenix.Api.Controllers.Base;
using Careenix.Api.DTO.Cv;
using Careenix.Business.Errors;
using Careenix.Business.Exceptions;
using Careenix.Business.Models;
using Careenix.Business.Services;
using Careenix.Business.Services.Ai;
using Careenix.Data.ValueObjects;
using Microsoft.AspNetCore.Mvc;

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
        var result = await cvService.GetAsync(id);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<CvResponse>> Create(CvModel cvModel)
    {
        var result = await cvService.CreateAsync(cvModel);

        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CvResponse>> Update(Guid id, CvModel cvModel)
    {
        var result = await cvService.UpdateAsync(id, cvModel);
        return Ok(result);
    }

    [HttpPatch("{id:guid}")]
    public async Task<ActionResult> Rename(Guid id, RenameCvRequest request)
    {
        await cvService.RenameAsync(id, request.Name);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await cvService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPost("{id:guid}/duplicate")]
    public async Task<ActionResult<CvResponse>> Duplicate(Guid id, [FromQuery] string language)
    {
        var result = await cvService.DuplicateAsync(id, language);

        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [HttpPost("{id:guid}/optimize")]
    public async Task<ActionResult<CvResponse>> Optimize(
        Guid id,
        [FromQuery] Guid vacancyId,
        [FromQuery] int matchPercent,
        CvModel cvModel)
    {
        var result = await cvService.OptimizeAsync(id, vacancyId, matchPercent, cvModel);

        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [HttpPost("{id:guid}/set-as-base")]
    public async Task<ActionResult> SetAsBase(Guid id)
    {
        await cvService.SetAsBaseAsync(id);
        return NoContent();
    }

    [HttpGet("base")]
    public async Task<ActionResult<BaseCvSummary[]>> GetBaseList()
    {
        var result = await cvService.GetBaseListAsync();
        return Ok(result);
    }

    [HttpGet("optimized")]
    public async Task<ActionResult<OptimizedCvSummary[]>> GetOptimizedList()
    {
        var result = await cvService.GetOptimizedListAsync();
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
        using var stream = request.File!.OpenReadStream();
        CvParseResult parsed = await cvParser.ParseAsync(textExtractor.Extract(stream), ct);

        var cvName = string.IsNullOrWhiteSpace(request.Name)
            ? Path.GetFileNameWithoutExtension(request.File!.FileName)
            : request.Name;

        var result = await cvService.CreateAsync(new CvModel
        {
            Name = cvName,
            Personal = parsed.Personal,
            Content = parsed.Content,
            TemplateId = DefaultTemplateId
        });

        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }
}
