using Application.DTOs.Items;
using Application.Interfaces;
using Application.Interfaces.Services;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace Application.Services;

/// <summary>
/// Implements item business logic and orchestrates repository operations.
/// </summary>
public class ItemService : IItemService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IDateTimeService _dateTimeService;
    private readonly ILogger<ItemService> _logger;

    public ItemService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IDateTimeService dateTimeService,
        ILogger<ItemService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _dateTimeService = dateTimeService;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ItemDto>> GetByProductIdAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        await EnsureProductExistsAsync(productId, cancellationToken);
        var items = await _unitOfWork.Items.GetByProductIdAsync(productId, cancellationToken);
        return _mapper.Map<IReadOnlyList<ItemDto>>(items);
    }

    public async Task<ItemDto> CreateAsync(
        int productId,
        CreateItemDto dto,
        string username,
        CancellationToken cancellationToken = default)
    {
        await EnsureProductExistsAsync(productId, cancellationToken);

        var item = _mapper.Map<Item>(dto);
        item.ProductId = productId;
        item.CreatedBy = username;
        item.CreatedOn = _dateTimeService.UtcNow;

        await _unitOfWork.Items.AddAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Item {ItemId} created for Product {ProductId} by {User}", item.Id, productId, username);
        return _mapper.Map<ItemDto>(item);
    }

    public async Task<ItemDto> UpdateAsync(
        int id,
        UpdateItemDto dto,
        string username,
        CancellationToken cancellationToken = default)
    {
        var item = await _unitOfWork.Items.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Item), id);

        item.Quantity = dto.Quantity;
        item.ModifiedBy = username;
        item.ModifiedOn = _dateTimeService.UtcNow;

        await _unitOfWork.Items.UpdateAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Item {ItemId} updated by {User}", id, username);
        return _mapper.Map<ItemDto>(item);
    }

    public async Task DeleteAsync(int id, string username, CancellationToken cancellationToken = default)
    {
        var item = await _unitOfWork.Items.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Item), id);

        item.IsDeleted = true;
        item.ModifiedBy = username;
        item.ModifiedOn = _dateTimeService.UtcNow;

        await _unitOfWork.Items.UpdateAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Item {ItemId} soft-deleted by {User}", id, username);
    }

    private async Task EnsureProductExistsAsync(int productId, CancellationToken cancellationToken)
    {
        var exists = await _unitOfWork.Products.ExistsAsync(p => p.Id == productId && !p.IsDeleted, cancellationToken);
        if (!exists)
        {
            throw new NotFoundException(nameof(Product), productId);
        }
    }
}
