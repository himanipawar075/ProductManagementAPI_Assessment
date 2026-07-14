using Application.Common;
using Domain.Entities;

namespace Application.Interfaces;

/// <summary>
/// Product-specific data access, including paged queries with search.
/// </summary>
public interface IProductRepository : IGenericRepository<Product>
{
    Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
        PaginationQuery query, CancellationToken cancellationToken = default);

    Task<Product?> GetWithItemsAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> NameExistsAsync(string productName, int? excludeId = null, CancellationToken cancellationToken = default);
}
