using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Infrastructure.Data;
using Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Tests.Repositories;

public class ProductRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly ProductRepository _repository;

    public ProductRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new ProductRepository(_context);
    }

    [Fact]
    public async Task GetPagedAsync_FiltersBySearchTerm()
    {
        await _context.Products.AddRangeAsync(
            new Product { ProductName = "Laptop Pro", CreatedBy = "admin", CreatedOn = DateTime.UtcNow },
            new Product { ProductName = "Mouse", CreatedBy = "admin", CreatedOn = DateTime.UtcNow });
        await _context.SaveChangesAsync();

        var (items, totalCount) = await _repository.GetPagedAsync(new Application.DTOs.Common.ProductQueryParameters
        {
            Page = 1,
            PageSize = 10,
            Search = "Laptop"
        });

        items.Should().HaveCount(1);
        totalCount.Should().Be(1);
        items.First().ProductName.Should().Contain("Laptop");
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
