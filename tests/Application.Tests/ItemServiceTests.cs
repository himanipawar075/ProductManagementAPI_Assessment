using Application.DTOs.Items;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace Application.Tests;

public class ItemServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IProductRepository> _productRepo = new();
    private readonly Mock<IItemRepository> _itemRepo = new();
    private readonly ItemService _sut;

    public ItemServiceTests()
    {
        _unitOfWork.SetupGet(u => u.Products).Returns(_productRepo.Object);
        _unitOfWork.SetupGet(u => u.Items).Returns(_itemRepo.Object);
        _sut = new ItemService(_unitOfWork.Object, Mock.Of<ILogger<ItemService>>());
    }

    [Fact]
    public async Task CreateAsync_WhenProductMissing_ThrowsNotFound()
    {
        _productRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var act = () => _sut.CreateAsync(1, new CreateItemRequest { Quantity = 5 });

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_WhenProductExists_AddsItem()
    {
        _productRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Product { Id = 1, ProductName = "P", CreatedBy = "s", CreatedOn = DateTime.UtcNow });

        var result = await _sut.CreateAsync(1, new CreateItemRequest { Quantity = 5 });

        result.ProductId.Should().Be(1);
        result.Quantity.Should().Be(5);
        _itemRepo.Verify(r => r.AddAsync(It.Is<Item>(i => i.ProductId == 1 && i.Quantity == 5),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WhenItemBelongsToDifferentProduct_ThrowsNotFound()
    {
        _itemRepo.Setup(r => r.GetByIdAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Item { Id = 10, ProductId = 999, Quantity = 1 });

        var act = () => _sut.GetByIdAsync(1, 10);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
