using Application.Common;
using Application.DTOs.Items;
using Application.Interfaces;
using Asp.Versioning;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.V1;

/// <summary>
/// Endpoints for the inventory items that belong to a product
/// (a "related resources" collection nested under the product URL).
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/products/{productId:int}/items")]
[Authorize]
[Produces("application/json")]
public class ItemsController : ControllerBase
{
    private readonly IItemService _itemService;

    public ItemsController(IItemService itemService)
    {
        _itemService = itemService;
    }

    /// <summary>Lists all inventory items for a product.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ItemDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByProduct(int productId, CancellationToken cancellationToken)
    {
        var items = await _itemService.GetByProductAsync(productId, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<ItemDto>>.Ok(items));
    }

    /// <summary>Gets a single item that belongs to the product.</summary>
    [HttpGet("{itemId:int}")]
    [ProducesResponseType(typeof(ApiResponse<ItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int productId, int itemId, CancellationToken cancellationToken)
    {
        var item = await _itemService.GetByIdAsync(productId, itemId, cancellationToken);
        return Ok(ApiResponse<ItemDto>.Ok(item));
    }

    /// <summary>Adds an inventory item to the product. Admin only.</summary>
    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(ApiResponse<ItemDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(int productId, [FromBody] CreateItemRequest request, CancellationToken cancellationToken)
    {
        var created = await _itemService.CreateAsync(productId, request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { productId, itemId = created.Id, version = "1.0" },
            ApiResponse<ItemDto>.Ok(created, "Item created."));
    }

    /// <summary>Updates an item's quantity. Admin only.</summary>
    [HttpPut("{itemId:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(ApiResponse<ItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int productId, int itemId, [FromBody] UpdateItemRequest request, CancellationToken cancellationToken)
    {
        var updated = await _itemService.UpdateAsync(productId, itemId, request, cancellationToken);
        return Ok(ApiResponse<ItemDto>.Ok(updated, "Item updated."));
    }

    /// <summary>Removes an item from the product. Admin only.</summary>
    [HttpDelete("{itemId:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int productId, int itemId, CancellationToken cancellationToken)
    {
        await _itemService.DeleteAsync(productId, itemId, cancellationToken);
        return NoContent();
    }
}
