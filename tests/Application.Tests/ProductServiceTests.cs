using Application.Common;
using Application.DTOs.Products;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace Application.Tests;

public class ProductServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IProductRepository> _productRepo = new();
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly ProductService _sut;

    public ProductServiceTests()
    {
        _unitOfWork.SetupGet(u => u.Products).Returns(_productRepo.Object);
        _currentUser.SetupGet(c => c.UserName).Returns("tester");
        _sut = new ProductService(_unitOfWork.Object, _currentUser.Object, Mock.Of<ILogger<ProductService>>());
    }

    [Fact]
    public async Task CreateAsync_WithUniqueName_PersistsAndStampsAuditInfo()
    {
        var request = new CreateProductRequest { ProductName = "Widget" };
        _productRepo.Setup(r => r.NameExistsAsync("Widget", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _sut.CreateAsync(request);

        result.ProductName.Should().Be("Widget");
        result.CreatedBy.Should().Be("tester");
        _productRepo.Verify(r => r.AddAsync(It.Is<Product>(p => p.ProductName == "Widget" && p.CreatedBy == "tester"),
            It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateName_ThrowsConflict()
    {
        var request = new CreateProductRequest { ProductName = "Duplicate" };
        _productRepo.Setup(r => r.NameExistsAsync("Duplicate", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var act = () => _sut.CreateAsync(request);

        await act.Should().ThrowAsync<ConflictException>();
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ThrowsNotFound()
    {
        _productRepo.Setup(r => r.GetWithItemsAsync(42, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var act = () => _sut.GetByIdAsync(42);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetByIdAsync_WhenFound_ReturnsDtoWithTotalQuantity()
    {
        var product = new Product
        {
            Id = 7,
            ProductName = "Gadget",
            CreatedBy = "seed",
            CreatedOn = DateTime.UtcNow,
            Items = new List<Item> { new() { Quantity = 3 }, new() { Quantity = 4 } }
        };
        _productRepo.Setup(r => r.GetWithItemsAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _sut.GetByIdAsync(7);

        result.Id.Should().Be(7);
        result.TotalQuantity.Should().Be(7);
    }

    [Fact]
    public async Task UpdateAsync_WhenMissing_ThrowsNotFound()
    {
        _productRepo.Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var act = () => _sut.UpdateAsync(5, new UpdateProductRequest { ProductName = "X" });

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetPagedAsync_ReturnsPagedResultWithMetadata()
    {
        var query = new PaginationQuery { PageNumber = 1, PageSize = 2 };
        var products = new List<Product>
        {
            new() { Id = 1, ProductName = "A", CreatedBy = "s", CreatedOn = DateTime.UtcNow },
            new() { Id = 2, ProductName = "B", CreatedBy = "s", CreatedOn = DateTime.UtcNow }
        };
        _productRepo.Setup(r => r.GetPagedAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync((products, 5));

        var result = await _sut.GetPagedAsync(query);

        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(5);
        result.TotalPages.Should().Be(3);
        result.HasNext.Should().BeTrue();
        result.HasPrevious.Should().BeFalse();
    }
}
