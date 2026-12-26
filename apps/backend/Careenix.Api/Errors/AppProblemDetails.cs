using Microsoft.AspNetCore.Mvc;

namespace Careenix.Api.Errors;

public sealed class AppProblemDetails : ProblemDetails
{
    public required string Code { get; init; }
}
