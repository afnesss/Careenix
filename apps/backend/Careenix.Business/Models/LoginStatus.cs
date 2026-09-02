namespace Careenix.Business.Models;

public enum LoginStatus
{
  Success,
  InvalidCredentials,
  EmailConfirmationNeeded,
  IdentityError
}