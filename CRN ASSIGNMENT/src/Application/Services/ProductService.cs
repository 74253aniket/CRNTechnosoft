using Application.DTOs.Common;
using Application.DTOs.Products;
using Application.Interfaces;
using Application.Interfaces.Services;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace Application.Services;

/// <summary>
/// Implements product business logic and orchestrates repository operations.
/// </summary>
public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IDateTimeService _dateTimeService;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IDateTimeService dateTimeService,
        ILogger<ProductService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _dateTimeService = dateTimeService;
        _logger = logger;
    }

    public async Task<PagedResponse<ProductDto>> GetAllAsync(
        ProductQueryParameters parameters,
        CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _unitOfWork.Products.GetPagedAsync(parameters, cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)parameters.PageSize);

        return new PagedResponse<ProductDto>
        {
            Items = _mapper.Map<IReadOnlyList<ProductDto>>(items),
            Pagination = new PaginationMetadata
            {
                Page = parameters.Page,
                PageSize = parameters.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasNextPage = parameters.Page < totalPages,
                HasPreviousPage = parameters.Page > 1
            }
        };
    }

    public async Task<ProductDetailDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdWithItemsAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), id);

        return _mapper.Map<ProductDetailDto>(product);
    }

    public async Task<ProductDto> CreateAsync(
        CreateProductDto dto,
        string username,
        CancellationToken cancellationToken = default)
    {
        var product = _mapper.Map<Product>(dto);
        product.CreatedBy = username;
        product.CreatedOn = _dateTimeService.UtcNow;

        await _unitOfWork.Products.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product {ProductId} created by {User}", product.Id, username);
        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> UpdateAsync(
        int id,
        UpdateProductDto dto,
        string username,
        CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), id);

        product.ProductName = dto.ProductName;
        product.ModifiedBy = username;
        product.ModifiedOn = _dateTimeService.UtcNow;

        await _unitOfWork.Products.UpdateAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product {ProductId} updated by {User}", id, username);
        return _mapper.Map<ProductDto>(product);
    }

    public async Task DeleteAsync(int id, string username, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), id);

        product.IsDeleted = true;
        product.ModifiedBy = username;
        product.ModifiedOn = _dateTimeService.UtcNow;

        await _unitOfWork.Products.UpdateAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product {ProductId} soft-deleted by {User}", id, username);
    }
}
