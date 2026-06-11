namespace Application.DTOs.Common;

/// <summary>
/// Paginated list response wrapper.
/// </summary>
public class PagedResponse<T>
{
    public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
    public PaginationMetadata Pagination { get; set; } = new();
}
