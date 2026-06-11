using Application.DTOs.Auth;
using FluentValidation;

namespace Application.Validators;

/// <summary>
/// Validates logout requests.
/// </summary>
public class LogoutDtoValidator : AbstractValidator<LogoutDto>
{
    public LogoutDtoValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty().WithMessage("RefreshToken is required.");
    }
}
