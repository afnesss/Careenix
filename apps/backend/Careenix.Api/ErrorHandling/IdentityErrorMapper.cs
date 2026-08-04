using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Careenix.Api.ErrorHandling;

public static class IdentityErrorMapper
{
  public static ActionResult Map(IdentityResult result)
  {

    var identityErrors = result.Errors.ToArray();

    var groupedErrors = identityErrors.GroupBy(GetErrorField);

    var errorsByField = groupedErrors.ToDictionary(
      group => group.Key,
      group => group
        .Select(error => error.Description)
        .Distinct()
        .ToArray());

    bool hasEmailConflict = identityErrors.Any(IsEmailConflict);

    int statusCode = hasEmailConflict
    ? StatusCodes.Status409Conflict
    : StatusCodes.Status400BadRequest;

    var problemDetails = new ValidationProblemDetails(errorsByField)
    {
      Status = statusCode,
      Title = hasEmailConflict
      ? "Email is already in use."
      : "Validation failed."
    };

    return new ObjectResult(problemDetails)
    {
      StatusCode = statusCode
    };

  }

  private static string GetErrorField(IdentityError error)
  {
    if (error.Code is
      "DuplicateEmail" or
      "DuplicateUserName" or
      "InvalidEmail" or
      "InvalidUserName")
    {
      return "email";
    }

    if (error.Code.StartsWith("Password", StringComparison.Ordinal))
    {
      return "password";
    }

    return "general";
  }

  private static bool IsEmailConflict(IdentityError error)
  {
    return error.Code is "DuplicateEmail" or "DuplicateUserName";
  }
}
