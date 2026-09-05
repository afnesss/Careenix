using Careenix.Business.Errors;
using Careenix.Business.Exceptions.Base;

namespace Careenix.Business.Exceptions;

public sealed class NotFoundException : AppException
{
    public NotFoundException(string code) : base(code)
    {
    }
}

public sealed class ForbiddenException : AppException
{
    public ForbiddenException(string code) : base(code)
    {
    }
}

public sealed class UnauthorizedException : AppException
{
    public UnauthorizedException(string code) : base(code)
    {
    }
}

public sealed class HandledException : AppException
{
    public HandledException(string code) : base(code)
    {
    }
}

public class InternalServerErrorException : Exception, IHasErrorCode
{
    public InternalServerErrorException()
        : this(ErrorCodes.Common.InternalServerError)
    {
    }

    public InternalServerErrorException(string code)
        : base(code)
    {
        Code = code;
    }

    public InternalServerErrorException(string code, Exception innerException)
        : base(code, innerException)
    {
        Code = code;
    }
    public string Code { get; }
}
