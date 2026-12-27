using Careenix.Api.Controllers.Base;
using Careenix.Api.DTO.Analysis;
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
        var analysis = await analysisService.GetAsync(vacancyId);

        return analysis is null ? NoContent() : Ok(analysis);
    }

    [HttpPost]
    public async Task<ActionResult<VacancyAnalysisResponse>> Analyze(
        Guid vacancyId,
        [FromQuery] AnalyzeVacancyFilter filter,
        CancellationToken ct)
    {
        var analysis = await analysisService.AnalyzeAsync(vacancyId, filter.CvId, filter.Language, ct);

        return Ok(analysis);
    }
}
