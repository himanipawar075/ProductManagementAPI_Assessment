using Application.Common;
using Application.DTOs.Auth;
using Application.DTOs.Items;
using Application.DTOs.Products;

namespace Application.Interfaces;

/// <summary>Business operations for products.</summary>
public interface IProductService
{
    Task<PagedResult<ProductDto>> GetPagedAsync(PaginationQuery query, CancellationToken cancellationToken = default);
    Task<ProductDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default);
    Task<ProductDto> UpdateAsync(int id, UpdateProductRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

/// <summary>Business operations for a product's inventory items.</summary>
public interface IItemService
{
    Task<IReadOnlyList<ItemDto>> GetByProductAsync(int productId, CancellationToken cancellationToken = default);
    Task<ItemDto> GetByIdAsync(int productId, int itemId, CancellationToken cancellationToken = default);
    Task<ItemDto> CreateAsync(int productId, CreateItemRequest request, CancellationToken cancellationToken = default);
    Task<ItemDto> UpdateAsync(int productId, int itemId, UpdateItemRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int productId, int itemId, CancellationToken cancellationToken = default);
}

/// <summary>Authentication and token lifecycle operations.</summary>
public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);
}
