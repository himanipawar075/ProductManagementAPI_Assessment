using Application.Common;
using Domain.Entities;
using FluentAssertions;
using Infrastructure.Data;
using Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Tests;

public class ProductRepositoryTests
{
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    private static async Task SeedAsync(ApplicationDbContext context)
    {
        context.Products.AddRange(
            new Product { ProductName = "Apple Laptop", CreatedBy = "s", CreatedOn = DateTime.UtcNow, Items = new List<Item> { new() { Quantity = 2 } } },
            new Product { ProductName = "Banana Phone", CreatedBy = "s", CreatedOn = DateTime.UtcNow },
            new Product { ProductName = "Apple Watch", CreatedBy = "s", CreatedOn = DateTime.UtcNow });
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task GetPagedAsync_AppliesSearchFilter()
    {
        await using var context = CreateContext();
        await SeedAsync(context);
        var repo = new ProductRepository(context);

        var (items, total) = await repo.GetPagedAsync(new PaginationQuery { Search = "Apple", PageNumber = 1, PageSize = 10 });

        total.Should().Be(2);
        items.Should().OnlyContain(p => p.ProductName.Contains("Apple"));
    }

    [Fact]
    public async Task GetPagedAsync_RespectsPageSize()
    {
        await using var context = CreateContext();
        await SeedAsync(context);
        var repo = new ProductRepository(context);

        var (items, total) = await repo.GetPagedAsync(new PaginationQuery { PageNumber = 1, PageSize = 2 });

        total.Should().Be(3);
        items.Should().HaveCount(2);
    }

    [Fact]
    public async Task NameExistsAsync_DetectsDuplicatesAndExcludesSelf()
    {
        await using var context = CreateContext();
        await SeedAsync(context);
        var repo = new ProductRepository(context);
        var existing = await context.Products.FirstAsync(p => p.ProductName == "Banana Phone");

        (await repo.NameExistsAsync("Banana Phone")).Should().BeTrue();
        (await repo.NameExistsAsync("Banana Phone", existing.Id)).Should().BeFalse();
        (await repo.NameExistsAsync("Nonexistent")).Should().BeFalse();
    }

    [Fact]
    public async Task GetWithItemsAsync_IncludesItems()
    {
        await using var context = CreateContext();
        await SeedAsync(context);
        var repo = new ProductRepository(context);
        var target = await context.Products.FirstAsync(p => p.ProductName == "Apple Laptop");

        var result = await repo.GetWithItemsAsync(target.Id);

        result.Should().NotBeNull();
        result!.Items.Should().HaveCount(1);
    }
}
