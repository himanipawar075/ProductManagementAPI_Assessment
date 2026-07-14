using Domain.Common;

namespace Domain.Entities;

/// <summary>
/// Application user used for JWT authentication and role-based authorization.
/// </summary>
public class User : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    /// <summary>Hashed password (never store plain text).</summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>Role name, e.g. "Admin" or "User".</summary>
    public string Role { get; set; } = Roles.User;

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
