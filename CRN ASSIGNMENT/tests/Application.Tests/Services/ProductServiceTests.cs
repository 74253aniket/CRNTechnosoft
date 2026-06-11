using Application.DTOs.Common;
using Application.DTOs.Products;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace Application.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IProductRepository> _productRepositoryMock = new();
    private readonly Mock<IMapper> _mapperMock = new();
    private readonly Mock<IDateTimeService> _dateTimeServiceMock = new();
    private readonly Mock<ILogger<ProductService>> _loggerMock = new();
    private readonly ProductService _sut;

    public ProductServiceTests()
    {
        _unitOfWorkMock.Setup(u => u.Products).Returns(_productRepositoryMock.Object);
        _dateTimeServiceMock.Setup(d => d.UtcNow).Returns(new DateTime(2026, 6, 10, 0, 0, 0, DateTimeKind.Utc));

        _sut = new ProductService(
            _unitOfWorkMock.Object,
            _mapperMock.Object,
            _dateTimeServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductNotFound_ThrowsNotFoundException()
    {
        _productRepositoryMock
            .Setup(r => r.GetByIdWithItemsAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var act = () => _sut.GetByIdAsync(1);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_CreatesProductAndReturnsDto()
    {
        var dto = new CreateProductDto { ProductName = "Laptop" };
        var product = new Product { Id = 1, ProductName = "Laptop" };
        var productDto = new ProductDto { Id = 1, ProductName = "Laptop" };

        _mapperMock.Setup(m => m.Map<Product>(dto)).Returns(product);
        _productRepositoryMock.Setup(r => r.AddAsync(product, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _mapperMock.Setup(m => m.Map<ProductDto>(product)).Returns(productDto);

        var result = await _sut.CreateAsync(dto, "admin@test.com");

        result.ProductName.Should().Be("Laptop");
        _productRepositoryMock.Verify(r => r.AddAsync(product, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsPagedResponse()
    {
        var parameters = new ProductQueryParameters { Page = 1, PageSize = 10 };
        var products = new List<Product> { new() { Id = 1, ProductName = "Laptop" } };

        _productRepositoryMock
            .Setup(r => r.GetPagedAsync(parameters, It.IsAny<CancellationToken>()))
            .ReturnsAsync((products, 1));

        _mapperMock
            .Setup(m => m.Map<IReadOnlyList<ProductDto>>(products))
            .Returns(new List<ProductDto> { new() { Id = 1, ProductName = "Laptop" } });

        var result = await _sut.GetAllAsync(parameters);

        result.Items.Should().HaveCount(1);
        result.Pagination.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task DeleteAsync_WhenProductNotFound_ThrowsNotFoundException()
    {
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var act = () => _sut.DeleteAsync(99, "admin@test.com");

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
