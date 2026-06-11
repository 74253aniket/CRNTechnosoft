using Application.DTOs.Items;

namespace Application.Interfaces.Services;

/// <summary>
/// Item business logic contract.
/// </summary>
public interface IItemService
{
    Task<IReadOnlyList<ItemDto>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<ItemDto> CreateAsync(int productId, CreateItemDto dto, string username, CancellationToken cancellationToken = default);
    Task<ItemDto> UpdateAsync(int id, UpdateItemDto dto, string username, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, string username, CancellationToken cancellationToken = default);
}
