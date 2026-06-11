namespace Domain.Entities;

/// <summary>
/// Represents an inventory item associated with a product.
/// </summary>
public class Item : BaseEntity
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public Product Product { get; set; } = null!;
}
