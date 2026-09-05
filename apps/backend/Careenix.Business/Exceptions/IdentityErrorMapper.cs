using Careenix.Business.Errors;

namespace Careenix.Business.Exceptions;

internal static class IdentityErrorMapper
{
  public static string ToAppErrorCode(string code)
      => code switch
      {
        "DuplicateEmail" => ErrorCodes.Auth.EmailAddressTaken,
        "PasswordTooShort" => ErrorCodes.Auth.InvalidPasswordFormat,
        "PasswordRequiresDigit" => ErrorCodes.Auth.InvalidPasswordFormat,
        "PasswordRequiresLower" => ErrorCodes.Auth.InvalidPasswordFormat,
        "PasswordRequiresUpper" => ErrorCodes.Auth.InvalidPasswordFormat,
        "PasswordRequiresNonAlphanumeric" => ErrorCodes.Auth.InvalidPasswordFormat,
        "PasswordRequiresUniqueChars" => ErrorCodes.Auth.InvalidPasswordFormat,
        "InvalidEmail" => ErrorCodes.Auth.InvalidEmailAddress,
        _ => code,
      };
}
