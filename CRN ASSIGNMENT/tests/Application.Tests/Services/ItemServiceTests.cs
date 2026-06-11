using Application.DTOs.Items;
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

public class ItemServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IProductRepository> _productRepositoryMock = new();
    private readonly Mock<IItemRepository> _itemRepositoryMock = new();
    private readonly Mock<IMapper> _mapperMock = new();
    private readonly Mock<IDateTimeService> _dateTimeServiceMock = new();
    private readonly Mock<ILogger<ItemService>> _loggerMock = new();
    private readonly ItemService _sut;

    public ItemServiceTests()
    {
        _unitOfWorkMock.Setup(u => u.Products).Returns(_productRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Items).Returns(_itemRepositoryMock.Object);
        _dateTimeServiceMock.Setup(d => d.UtcNow).Returns(new DateTime(2026, 6, 10, 0, 0, 0, DateTimeKind.Utc));

        _sut = new ItemService(
            _unitOfWorkMock.Object,
            _mapperMock.Object,
            _dateTimeServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task CreateAsync_WhenProductNotFound_ThrowsNotFoundException()
    {
        _productRepositoryMock
            .Setup(r => r.ExistsAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Product, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var act = () => _sut.CreateAsync(1, new CreateItemDto { Quantity = 5 }, "admin@test.com");

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_CreatesItemSuccessfully()
    {
        var dto = new CreateItemDto { Quantity = 10 };
        var item = new Item { Id = 1, ProductId = 1, Quantity = 10 };
        var itemDto = new ItemDto { Id = 1, ProductId = 1, Quantity = 10 };

        _productRepositoryMock
            .Setup(r => r.ExistsAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Product, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mapperMock.Setup(m => m.Map<Item>(dto)).Returns(item);
        _itemRepositoryMock.Setup(r => r.AddAsync(item, It.IsAny<CancellationToken>())).ReturnsAsync(item);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _mapperMock.Setup(m => m.Map<ItemDto>(item)).Returns(itemDto);

        var result = await _sut.CreateAsync(1, dto, "admin@test.com");

        result.Quantity.Should().Be(10);
    }

    [Fact]
    public async Task UpdateAsync_WhenItemNotFound_ThrowsNotFoundException()
    {
        _itemRepositoryMock
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Item?)null);

        var act = () => _sut.UpdateAsync(1, new UpdateItemDto { Quantity = 5 }, "admin@test.com");

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
