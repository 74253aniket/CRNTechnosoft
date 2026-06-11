using Application.DTOs.Items;
using FluentValidation;

namespace Application.Validators;

/// <summary>
/// Validates item update requests.
/// </summary>
public class UpdateItemDtoValidator : AbstractValidator<UpdateItemDto>
{
    public UpdateItemDtoValidator()
    {
        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0.");
    }
}
