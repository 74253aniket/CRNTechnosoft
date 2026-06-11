using Application.DTOs.Common;
using Application.DTOs.Products;
using Application.Interfaces.Services;
using Asp.Versioning;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers;

/// <summary>
/// Product management endpoints with role-based authorization.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/products")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>
    /// Gets a paginated list of products with search, sort, and filter support.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<ProductDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResponse<ProductDto>>>> GetAll(
        [FromQuery] ProductQueryParameters parameters,
        CancellationToken cancellationToken)
    {
        var result = await _productService.GetAllAsync(parameters, cancellationToken);
        return Ok(Wrap(result));
    }

    /// <summary>
    /// Gets product details including related items.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ProductDetailDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ProductDetailDto>>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _productService.GetByIdAsync(id, cancellationToken);
        return Ok(Wrap(result));
    }

    /// <summary>
    /// Creates a new product. Admin only.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = UserRole.Admin)]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> Create(
        [FromBody] CreateProductDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _productService.CreateAsync(dto, GetUsername(), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id, version = "1.0" }, Wrap(result, "Product created successfully."));
    }

    /// <summary>
    /// Updates an existing product. Admin only.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = UserRole.Admin)]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> Update(
        int id,
        [FromBody] UpdateProductDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _productService.UpdateAsync(id, dto, GetUsername(), cancellationToken);
        return Ok(Wrap(result, "Product updated successfully."));
    }

    /// <summary>
    /// Soft-deletes a product. Admin only.
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRole.Admin)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await _productService.DeleteAsync(id, GetUsername(), cancellationToken);
        return Ok(Wrap<object>(null!, "Product deleted successfully."));
    }

    private string GetUsername() =>
        User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name ?? "system";

    private ApiResponse<T> Wrap<T>(T data, string message = "Request completed successfully.") =>
        ApiResponse<T>.Ok(data, message, HttpContext.Items[CorrelationIdConstants.ItemName]?.ToString());
}
