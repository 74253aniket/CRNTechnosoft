namespace Application.DTOs.Products;

/// <summary>
/// Request model for updating a product.
/// </summary>
public class UpdateProductDto
{
    public string ProductName { get; set; } = string.Empty;
}
