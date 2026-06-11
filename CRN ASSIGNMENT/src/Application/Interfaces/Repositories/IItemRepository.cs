using Domain.Entities;

namespace Application.Interfaces.Repositories;

/// <summary>
/// Item-specific repository contract.
/// </summary>
public interface IItemRepository : IGenericRepository<Item>
{
    Task<IReadOnlyList<Item>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default);
}
