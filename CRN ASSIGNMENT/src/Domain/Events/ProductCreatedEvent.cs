namespace Domain.Events;

/// <summary>
/// Domain event raised when a new product is created.
/// </summary>
public class ProductCreatedEvent
{
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public string CreatedBy { get; init; } = string.Empty;
    public DateTime CreatedOn { get; init; }
}
