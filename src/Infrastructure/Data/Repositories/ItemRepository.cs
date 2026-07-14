using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories;

public class ItemRepository : GenericRepository<Item>, IItemRepository
{
    public ItemRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Item>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default) =>
        await DbSet.AsNoTracking()
            .Where(i => i.ProductId == productId)
            .OrderBy(i => i.Id)
            .ToListAsync(cancellationToken);
}
