using Application.DTOs.Items;
using FluentValidation;

namespace Application.Validators;

/// <summary>
/// Validates item creation requests.
/// </summary>
public class CreateItemDtoValidator : AbstractValidator<CreateItemDto>
{
    public CreateItemDtoValidator()
    {
        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0.");
    }
}
