namespace Application.DTOs.Products;

/// <summary>
/// Detailed product DTO including related items.
/// </summary>
public class ProductDetailDto : ProductDto
{
    public IList<Items.ItemDto> Items { get; set; } = new List<Items.ItemDto>();
}
