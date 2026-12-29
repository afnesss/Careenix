using Careenix.Api.Controllers.Base;
using Careenix.Api.DTO.Analysis;
using Careenix.Business.Models;
using Careenix.Business.Services;
using Careenix.Data.ValueObjects;
using Microsoft.AspNetCore.Mvc;

namespace Careenix.Api.Controllers;

[Route("api/vacancies/{vacancyId:guid}/analysis")]
public class AnalysisController(
    IVacancyAnalysisService analysisService,
    ICvSuggestionService suggestionService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<VacancyAnalysisResponse>> Get(Guid vacancyId)
    {
        var analysis = await analysisService.GetAsync(vacancyId);

        return analysis is null ? NoContent() : Ok(analysis);
    }

    [HttpPost]
    public async Task<ActionResult<VacancyAnalysisResponse>> Analyze(
        Guid vacancyId,
        [FromQuery] AnalysisQuery query,
        CancellationToken ct)
    {
        var analysis = await analysisService.AnalyzeAsync(vacancyId, query.CvId, query.Language, ct);

        return Ok(analysis);
    }

    [HttpPost("suggestions")]
    public async Task<ActionResult<List<CvSuggestion>>> Suggest(
        Guid vacancyId,
        [FromQuery] AnalysisQuery query,
        CancellationToken ct)
    {
        var suggestions = await suggestionService.GenerateAsync(vacancyId, query.CvId, query.Language, ct);

        return Ok(suggestions);
    }

    [HttpDelete("suggestions")]
    public async Task<IActionResult> DeleteSuggestions(
        Guid vacancyId,
        [FromBody] string[] ids,
        CancellationToken ct)
    {
        await suggestionService.DeleteAsync(vacancyId, ids, ct);

        return NoContent();
    }
}
