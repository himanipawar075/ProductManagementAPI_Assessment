using Application.DTOs.Items;
using Application.Interfaces;
using Application.Mapping;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class ItemService : IItemService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ItemService> _logger;

    public ItemService(IUnitOfWork unitOfWork, ILogger<ItemService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ItemDto>> GetByProductAsync(int productId, CancellationToken cancellationToken = default)
    {
        await EnsureProductExistsAsync(productId, cancellationToken);
        var items = await _unitOfWork.Items.GetByProductIdAsync(productId, cancellationToken);
        return items.Select(i => i.ToDto()).ToList();
    }

    public async Task<ItemDto> GetByIdAsync(int productId, int itemId, CancellationToken cancellationToken = default)
    {
        var item = await GetOwnedItemAsync(productId, itemId, cancellationToken);
        return item.ToDto();
    }

    public async Task<ItemDto> CreateAsync(int productId, CreateItemRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureProductExistsAsync(productId, cancellationToken);

        var item = new Item
        {
            ProductId = productId,
            Quantity = request.Quantity
        };

        await _unitOfWork.Items.AddAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Item {ItemId} added to product {ProductId}", item.Id, productId);
        return item.ToDto();
    }

    public async Task<ItemDto> UpdateAsync(int productId, int itemId, UpdateItemRequest request, CancellationToken cancellationToken = default)
    {
        var item = await GetOwnedItemAsync(productId, itemId, cancellationToken);

        item.Quantity = request.Quantity;
        _unitOfWork.Items.Update(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Item {ItemId} updated for product {ProductId}", itemId, productId);
        return item.ToDto();
    }

    public async Task DeleteAsync(int productId, int itemId, CancellationToken cancellationToken = default)
    {
        var item = await GetOwnedItemAsync(productId, itemId, cancellationToken);
        _unitOfWork.Items.Remove(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Item {ItemId} deleted from product {ProductId}", itemId, productId);
    }

    private async Task EnsureProductExistsAsync(int productId, CancellationToken cancellationToken)
    {
        if (await _unitOfWork.Products.GetByIdAsync(productId, cancellationToken) is null)
            throw new NotFoundException(nameof(Product), productId);
    }

    private async Task<Item> GetOwnedItemAsync(int productId, int itemId, CancellationToken cancellationToken)
    {
        var item = await _unitOfWork.Items.GetByIdAsync(itemId, cancellationToken);
        if (item is null || item.ProductId != productId)
            throw new NotFoundException($"Item ({itemId}) was not found for product ({productId}).");
        return item;
    }
}
