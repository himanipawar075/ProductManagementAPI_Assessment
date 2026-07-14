using Application.Common;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context) { }

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
        PaginationQuery query, CancellationToken cancellationToken = default)
    {
        // Read-only query: no change tracking, include items for total quantity.
        var queryable = DbSet.AsNoTracking().Include(p => p.Items).AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            queryable = queryable.Where(p => p.ProductName.Contains(term));
        }

        var totalCount = await queryable.CountAsync(cancellationToken);

        var items = await queryable
            .OrderBy(p => p.Id)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<Product?> GetWithItemsAsync(int id, CancellationToken cancellationToken = default) =>
        await DbSet.AsNoTracking()
            .Include(p => p.Items)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<bool> NameExistsAsync(string productName, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var name = productName.Trim();
        return await DbSet.AsNoTracking()
            .AnyAsync(p => p.ProductName == name && (excludeId == null || p.Id != excludeId), cancellationToken);
    }
}
