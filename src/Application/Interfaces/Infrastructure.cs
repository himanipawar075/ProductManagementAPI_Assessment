using Domain.Entities;

namespace Application.Interfaces;

/// <summary>Generates JWT access tokens and opaque refresh tokens.</summary>
public interface IJwtTokenService
{
    (string Token, DateTime ExpiresOn) CreateAccessToken(User user);
    string CreateRefreshToken();
}

/// <summary>Hashes and verifies user passwords.</summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string hash, string password);
}

/// <summary>Provides information about the currently authenticated caller.</summary>
public interface ICurrentUser
{
    string UserName { get; }
    bool IsAuthenticated { get; }
}
