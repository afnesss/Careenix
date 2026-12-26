using System.ComponentModel.DataAnnotations;

namespace Careenix.Api.DTO.Auth;

public sealed class LoginRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = default!;

    [Required]
    public string Password { get; set; } = default!;
}

public sealed class RegisterRequest
{

    [Required]
    [EmailAddress]
    public string Email { get; set; } = default!;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = default!;

    [MaxLength(50)]
    public string? DisplayName { get; set; }
}

public sealed class ConfirmEmailRequest
{
    [Required]
    public string UserId { get; set; } = default!;

    [Required]
    public string Code { get; set; } = default!;
}

public sealed class ForgotPasswordRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = default!;
}

public sealed class ResetPasswordRequest
{
    [Required]
    public string UserId { get; set; } = default!;

    [Required]
    public string Code { get; set; } = default!;

    [Required]
    [MinLength(8)]
    public string NewPassword { get; set; } = default!;
}