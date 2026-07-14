using Domain.Entities;

namespace Application.Interfaces;

/// <summary>Item-specific data access.</summary>
public interface IItemRepository : IGenericRepository<Item>
{
    Task<IReadOnlyList<Item>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default);
}
