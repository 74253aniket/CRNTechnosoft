using Application.Interfaces.Repositories;

namespace Application.Interfaces;

/// <summary>
/// Unit of Work pattern contract coordinating repository transactions.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IProductRepository Products { get; }
    IItemRepository Items { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
