namespace Application.Interfaces;

/// <summary>
/// Coordinates repositories and commits changes as a single transaction.
/// </summary>
public interface IUnitOfWork
{
    IProductRepository Products { get; }
    IItemRepository Items { get; }
    IUserRepository Users { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
