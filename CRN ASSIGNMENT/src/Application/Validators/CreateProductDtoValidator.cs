using Application.DTOs.Products;
using FluentValidation;

namespace Application.Validators;

/// <summary>
/// Validates product creation requests.
/// </summary>
public class CreateProductDtoValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductDtoValidator()
    {
        RuleFor(x => x.ProductName)
            .NotEmpty().WithMessage("ProductName is required.")
            .MaximumLength(255).WithMessage("ProductName must not exceed 255 characters.");
    }
}
