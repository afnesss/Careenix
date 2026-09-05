using Careenix.Business.Errors;

namespace Careenix.Business.Exceptions.Base;

public class AppException : Exception, IHasErrorCode
{
    public AppException(string code) : base(code)
    {
        Code = code;
    }

    public string Code { get; }
}
