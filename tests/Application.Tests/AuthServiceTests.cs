using Application.Common;
using Application.DTOs.Auth;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace Application.Tests;

public class AuthServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IJwtTokenService> _tokenService = new();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _unitOfWork.SetupGet(u => u.Users).Returns(_userRepo.Object);
        _tokenService.Setup(t => t.CreateAccessToken(It.IsAny<User>()))
            .Returns(("access-token", DateTime.UtcNow.AddMinutes(15)));
        _tokenService.Setup(t => t.CreateRefreshToken()).Returns("refresh-token");

        var settings = Options.Create(new JwtSettings { RefreshTokenDays = 7 });
        _sut = new AuthService(_unitOfWork.Object, _passwordHasher.Object, _tokenService.Object,
            settings, Mock.Of<ILogger<AuthService>>());
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsTokens()
    {
        var user = new User { Id = 1, Username = "john", Role = Roles.User, PasswordHash = "hash" };
        _userRepo.Setup(r => r.GetByUsernameAsync("john", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _passwordHasher.Setup(h => h.Verify("hash", "secret")).Returns(true);

        var result = await _sut.LoginAsync(new LoginRequest { Username = "john", Password = "secret" });

        result.AccessToken.Should().Be("access-token");
        result.RefreshToken.Should().Be("refresh-token");
        result.Username.Should().Be("john");
    }

    [Fact]
    public async Task LoginAsync_WithBadPassword_ThrowsUnauthorized()
    {
        var user = new User { Id = 1, Username = "john", PasswordHash = "hash" };
        _userRepo.Setup(r => r.GetByUsernameAsync("john", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _passwordHasher.Setup(h => h.Verify("hash", "wrong")).Returns(false);

        var act = () => _sut.LoginAsync(new LoginRequest { Username = "john", Password = "wrong" });

        await act.Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task RegisterAsync_WhenUserExists_ThrowsConflict()
    {
        _userRepo.Setup(r => r.UsernameOrEmailExistsAsync("john", "john@x.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var act = () => _sut.RegisterAsync(new RegisterRequest { Username = "john", Email = "john@x.com", Password = "secret1" });

        await act.Should().ThrowAsync<ConflictException>();
    }
}
