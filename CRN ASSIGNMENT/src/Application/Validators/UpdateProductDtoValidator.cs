using Application.DTOs.Products;
using FluentValidation;

namespace Application.Validators;

/// <summary>
/// Validates product update requests.
/// </summary>
public class UpdateProductDtoValidator : AbstractValidator<UpdateProductDto>
{
    public UpdateProductDtoValidator()
    {
        RuleFor(x => x.ProductName)
            .NotEmpty().WithMessage("ProductName is required.")
            .MaximumLength(255).WithMessage("ProductName must not exceed 255 characters.");
    }
}
