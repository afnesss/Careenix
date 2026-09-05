namespace Careenix.Business.Exceptions.Base;

public class AppException : Exception
{
    public AppException(string code, Exception? innerException = null) : base(code, innerException)
    {
        Code = code;
    }

    public string Code { get; }
}
