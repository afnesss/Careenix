using Careenix.Api.Errors;
using Careenix.Business.Errors;
using Careenix.Business.Exceptions;
using Careenix.Business.Exceptions.Base;
using Microsoft.AspNetCore.Diagnostics;

namespace Careenix.Api.Middleware;

public sealed class GlobalExceptionHandler(
  ILogger<GlobalExceptionHandler> logger,
  IHostEnvironment hostEnvironment,
  IProblemDetailsService problemDetailsService) : IExceptionHandler
{
  public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
  {
    var (statusCode, title, type) = GetExceptionDetails(exception);
    var errorCode = GetErrorCode(exception);

    using (logger.BeginScope(new Dictionary<string, string?>
    {
      ["ErrorCode"] = errorCode,
      ["HttpStatus"] = statusCode.ToString(),
      ["ExceptionType"] = exception.GetType().FullName ?? exception.GetType().Name,
      ["RequestPath"] = httpContext.Request.Path.Value ?? string.Empty,
      ["RequestMethod"] = httpContext.Request.Method
    }))
    {
      logger.LogError(exception,
      "Unhandled exception: {ExceptionType} Code={ErrorCode} Path={Path}",
      exception.GetType().Name,
      errorCode,
      httpContext.Request.Path);
    }

    var problemDetails = new AppProblemDetails
    {
      Code = errorCode,
      Title = title,
      Status = statusCode,
      Type = type,
      Detail = GetSafeExceptionMessage(exception),
      Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}"
    };

    httpContext.Response.StatusCode = statusCode;

    await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
    {
      HttpContext = httpContext,
      ProblemDetails = problemDetails,
      Exception = exception
    });

    return true;
  }

  private string GetSafeExceptionMessage(Exception exception)
  {
    if (!hostEnvironment.IsProduction())
      return exception.Message;

    return exception switch
    {
      NotFoundException or
      ConflictException or
      HandledException or
      UnauthorizedException or
      ForbiddenException or
      InternalServerErrorException => exception.Message,

      _ => "An unexpected error occurred. Please try again later."
    };
  }
  private static (int StatusCode, string Title, string Type) GetExceptionDetails(Exception exception)
      => exception switch
      {
        NotFoundException => (404, "Not Found", "https://httpstatuses.com/404"),
        HandledException => (400, "Bad Request", "https://httpstatuses.com/400"),
        ConflictException => (409, "Conflict", "https://httpstatuses.com/409"),
        UnauthorizedException => (401, "Unauthorized", "https://httpstatuses.com/401"),
        ForbiddenException => (403, "Forbidden", "https://httpstatuses.com/403"),
        InternalServerErrorException => (500, "Internal Server Error", "https://httpstatuses.com/500"),

        // Default
        _ => (500, "Internal Server Error", "https://httpstatuses.com/500")
      };

  private static string GetErrorCode(Exception exception)
    => exception switch
    {
      AppException withCode => withCode.Code,
      _ => ErrorCodes.Common.InternalServerError
    };
}
