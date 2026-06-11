using Application.DTOs.Common;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

/// <summary>
/// Product-specific repository contract with query support.
/// </summary>
public interface IProductRepository : IGenericRepository<Product>
{
    Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
        ProductQueryParameters parameters,
        CancellationToken cancellationToken = default);

    Task<Product?> GetByIdWithItemsAsync(int id, CancellationToken cancellationToken = default);
}
