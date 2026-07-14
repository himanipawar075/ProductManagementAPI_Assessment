using Application.Common;
using Application.DTOs.Products;
using Application.Interfaces;
using Application.Mapping;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IUnitOfWork unitOfWork, ICurrentUser currentUser, ILogger<ProductService> logger)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<PagedResult<ProductDto>> GetPagedAsync(PaginationQuery query, CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _unitOfWork.Products.GetPagedAsync(query, cancellationToken);
        var dtos = items.Select(p => p.ToDto()).ToList();
        return new PagedResult<ProductDto>(dtos, totalCount, query.PageNumber, query.PageSize);
    }

    public async Task<ProductDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetWithItemsAsync(id, cancellationToken)
                      ?? throw new NotFoundException(nameof(Product), id);
        return product.ToDto();
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        if (await _unitOfWork.Products.NameExistsAsync(request.ProductName, null, cancellationToken))
            throw new ConflictException($"A product named '{request.ProductName}' already exists.");

        var product = new Product
        {
            ProductName = request.ProductName.Trim(),
            CreatedBy = _currentUser.UserName,
            CreatedOn = DateTime.UtcNow
        };

        await _unitOfWork.Products.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product {ProductId} created by {User}", product.Id, _currentUser.UserName);
        return product.ToDto();
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken)
                      ?? throw new NotFoundException(nameof(Product), id);

        if (await _unitOfWork.Products.NameExistsAsync(request.ProductName, id, cancellationToken))
            throw new ConflictException($"A product named '{request.ProductName}' already exists.");

        product.ProductName = request.ProductName.Trim();
        product.ModifiedBy = _currentUser.UserName;
        product.ModifiedOn = DateTime.UtcNow;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product {ProductId} updated by {User}", product.Id, _currentUser.UserName);
        return product.ToDto();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken)
                      ?? throw new NotFoundException(nameof(Product), id);

        _unitOfWork.Products.Remove(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product {ProductId} deleted by {User}", id, _currentUser.UserName);
    }
}
