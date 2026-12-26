using Careenix.Api.Controllers.Base;
using Careenix.Business.Models;
using Careenix.Business.Services;
using Microsoft.AspNetCore.Mvc;

namespace Careenix.Api.Controllers;

[Route("api/vacancies/{vacancyId:guid}/analysis")]
public class AnalysisController(IVacancyAnalysisService analysisService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<VacancyAnalysisResponse>> Get(Guid vacancyId)
    {
        var analysis = await analysisService.GetAsync(UserId!, vacancyId);

        return analysis is null ? NoContent() : Ok(analysis);
    }

    [HttpPost]
    public async Task<ActionResult<VacancyAnalysisResponse>> Analyze(
        Guid vacancyId,
        [FromQuery] Guid cvId,
        [FromQuery] string language,
        CancellationToken ct)
    {
        var analysis = await analysisService.AnalyzeAsync(UserId!, vacancyId, cvId, language, ct);

        return Ok(analysis);
    }
}
