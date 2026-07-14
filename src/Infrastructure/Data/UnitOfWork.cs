using Application.Interfaces;
using Infrastructure.Data.Repositories;

namespace Infrastructure.Data;

/// <summary>
/// Wraps the DbContext and exposes repositories that share the same context,
/// committing all pending changes in a single SaveChanges call.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public IProductRepository Products { get; }
    public IItemRepository Items { get; }
    public IUserRepository Users { get; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Products = new ProductRepository(context);
        Items = new ItemRepository(context);
        Users = new UserRepository(context);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
