using Application.DTOs.Common;
using Application.DTOs.Items;
using Application.Interfaces.Services;
using Asp.Versioning;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers;

/// <summary>
/// Item management endpoints nested under products and by item id.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Authorize]
public class ItemsController : ControllerBase
{
    private readonly IItemService _itemService;

    public ItemsController(IItemService itemService)
    {
        _itemService = itemService;
    }

    /// <summary>
    /// Gets all items for a product.
    /// </summary>
    [HttpGet("api/v{version:apiVersion}/products/{productId:int}/items")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ItemDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ItemDto>>>> GetByProductId(
        int productId,
        CancellationToken cancellationToken)
    {
        var result = await _itemService.GetByProductIdAsync(productId, cancellationToken);
        return Ok(Wrap(result));
    }

    /// <summary>
    /// Creates an item under a product. Admin only.
    /// </summary>
    [HttpPost("api/v{version:apiVersion}/products/{productId:int}/items")]
    [Authorize(Roles = UserRole.Admin)]
    [ProducesResponseType(typeof(ApiResponse<ItemDto>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<ItemDto>>> Create(
        int productId,
        [FromBody] CreateItemDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _itemService.CreateAsync(productId, dto, GetUsername(), cancellationToken);
        return CreatedAtAction(nameof(GetByProductId), new { productId, version = "1.0" }, Wrap(result, "Item created successfully."));
    }

    /// <summary>
    /// Updates an item. Admin only.
    /// </summary>
    [HttpPut("api/v{version:apiVersion}/items/{id:int}")]
    [Authorize(Roles = UserRole.Admin)]
    [ProducesResponseType(typeof(ApiResponse<ItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ItemDto>>> Update(
        int id,
        [FromBody] UpdateItemDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _itemService.UpdateAsync(id, dto, GetUsername(), cancellationToken);
        return Ok(Wrap(result, "Item updated successfully."));
    }

    /// <summary>
    /// Soft-deletes an item. Admin only.
    /// </summary>
    [HttpDelete("api/v{version:apiVersion}/items/{id:int}")]
    [Authorize(Roles = UserRole.Admin)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await _itemService.DeleteAsync(id, GetUsername(), cancellationToken);
        return Ok(Wrap<object>(null!, "Item deleted successfully."));
    }

    private string GetUsername() =>
        User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name ?? "system";

    private ApiResponse<T> Wrap<T>(T data, string message = "Request completed successfully.") =>
        ApiResponse<T>.Ok(data, message, HttpContext.Items[CorrelationIdConstants.ItemName]?.ToString());
}
