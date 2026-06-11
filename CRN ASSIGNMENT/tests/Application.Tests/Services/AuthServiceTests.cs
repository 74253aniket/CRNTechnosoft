using Application.DTOs.Auth;
using Application.Interfaces;
using Application.Interfaces.Services;
using Application.Services;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Moq;

namespace Application.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
    private readonly Mock<ITokenService> _tokenServiceMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IDateTimeService> _dateTimeServiceMock = new();
    private readonly Mock<ILogger<AuthService>> _loggerMock = new();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
        _userManagerMock = new Mock<UserManager<ApplicationUser>>(
            userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

        _dateTimeServiceMock.Setup(d => d.UtcNow).Returns(new DateTime(2026, 6, 10, 0, 0, 0, DateTimeKind.Utc));

        _sut = new AuthService(
            _userManagerMock.Object,
            _tokenServiceMock.Object,
            _unitOfWorkMock.Object,
            _dateTimeServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task LoginAsync_WithInvalidEmail_ThrowsUnauthorizedException()
    {
        _userManagerMock
            .Setup(u => u.FindByEmailAsync("unknown@test.com"))
            .ReturnsAsync((ApplicationUser?)null);

        var act = () => _sut.LoginAsync(new LoginDto { Email = "unknown@test.com", Password = "Pass@123" }, "127.0.0.1");

        await act.Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailExists_ThrowsValidationException()
    {
        _userManagerMock
            .Setup(u => u.FindByEmailAsync("existing@test.com"))
            .ReturnsAsync(new ApplicationUser { Email = "existing@test.com" });

        var act = () => _sut.RegisterAsync(new RegisterDto
        {
            Email = "existing@test.com",
            Password = "Pass@12345",
            ConfirmPassword = "Pass@12345",
            FirstName = "Test",
            LastName = "User"
        }, "127.0.0.1");

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsAuthResponse()
    {
        var user = new ApplicationUser { Id = "1", Email = "user@test.com", UserName = "user@test.com" };

        _userManagerMock.Setup(u => u.FindByEmailAsync("user@test.com")).ReturnsAsync(user);
        _userManagerMock
            .Setup(u => u.CheckPasswordAsync(user, "Pass@12345"))
            .ReturnsAsync(true);
        _userManagerMock.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { UserRole.User });
        _tokenServiceMock.Setup(t => t.GenerateAccessToken(user, It.IsAny<IList<string>>())).Returns("access-token");
        _tokenServiceMock.Setup(t => t.GenerateRefreshToken(It.IsAny<string>())).Returns(new RefreshToken { Token = "refresh-token" });
        _userManagerMock.Setup(u => u.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var result = await _sut.LoginAsync(new LoginDto { Email = "user@test.com", Password = "Pass@12345" }, "127.0.0.1");

        result.AccessToken.Should().Be("access-token");
        result.RefreshToken.Should().Be("refresh-token");
    }
}
