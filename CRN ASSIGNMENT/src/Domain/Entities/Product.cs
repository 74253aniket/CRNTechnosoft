namespace Domain.Entities;

/// <summary>
/// Represents a product aggregate root containing related items.
/// </summary>
public class Product : BaseEntity
{
    public string ProductName { get; set; } = string.Empty;
    public ICollection<Item> Items { get; set; } = new List<Item>();
}
