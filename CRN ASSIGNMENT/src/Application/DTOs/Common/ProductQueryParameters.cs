namespace Application.DTOs.Common;

/// <summary>
/// Query parameters for paginated, sorted, and filtered product lists.
/// </summary>
public class ProductQueryParameters
{
    private const int MaxPageSize = 100;
    private int _pageSize = 10;

    public int Page { get; set; } = 1;
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
    }

    public string? Search { get; set; }
    public string SortBy { get; set; } = "ProductName";
    public bool SortDescending { get; set; }
}
