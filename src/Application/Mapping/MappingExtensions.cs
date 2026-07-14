using Application.DTOs.Items;
using Application.DTOs.Products;
using Domain.Entities;

namespace Application.Mapping;

/// <summary>
/// Lightweight, allocation-friendly manual mapping between domain entities
/// and DTOs. Kept in one place so mapping rules are easy to find and test.
/// </summary>
public static class MappingExtensions
{
    public static ProductDto ToDto(this Product product) => new()
    {
        Id = product.Id,
        ProductName = product.ProductName,
        CreatedBy = product.CreatedBy,
        CreatedOn = product.CreatedOn,
        ModifiedBy = product.ModifiedBy,
        ModifiedOn = product.ModifiedOn,
        TotalQuantity = product.Items?.Sum(i => i.Quantity) ?? 0
    };

    public static ItemDto ToDto(this Item item) => new()
    {
        Id = item.Id,
        ProductId = item.ProductId,
        Quantity = item.Quantity
    };
}
