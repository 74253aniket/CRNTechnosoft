namespace Application.DTOs.Products;

/// <summary>
/// Request model for creating a product.
/// </summary>
public class CreateProductDto
{
    public string ProductName { get; set; } = string.Empty;
}
