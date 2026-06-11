namespace Application.DTOs.Items;

/// <summary>
/// Request model for creating an item under a product.
/// </summary>
public class CreateItemDto
{
    public int Quantity { get; set; }
}
