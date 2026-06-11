using Application.DTOs.Auth;
using Application.DTOs.Common;
using Application.DTOs.Products;

namespace Application.Interfaces.Services;

/// <summary>
/// Product business logic contract.
/// </summary>
public interface IProductService
{
    Task<PagedResponse<ProductDto>> GetAllAsync(ProductQueryParameters parameters, CancellationToken cancellationToken = default);
    Task<ProductDetailDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ProductDto> CreateAsync(CreateProductDto dto, string username, CancellationToken cancellationToken = default);
    Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto, string username, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, string username, CancellationToken cancellationToken = default);
}
