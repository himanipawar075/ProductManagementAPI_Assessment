using Domain.Entities;

namespace Application.Interfaces;

/// <summary>User and refresh-token data access for authentication.</summary>
public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<bool> UsernameOrEmailExistsAsync(string username, string email, CancellationToken cancellationToken = default);
    Task<User?> GetByRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
}
