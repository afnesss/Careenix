namespace Careenix.Business.Authentication.Models;

public enum LoginStatus
{
  Success,
  InvalidCredentials,
  EmailConfirmationNeeded,
  IdentityError
}