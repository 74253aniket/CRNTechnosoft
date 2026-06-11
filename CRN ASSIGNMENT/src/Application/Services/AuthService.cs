using Application.DTOs.Auth;
using Application.Interfaces;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Application.Services;

/// <summary>
/// Implements authentication flows including JWT and refresh token rotation.
/// </summary>
public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeService _dateTimeService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        ITokenService tokenService,
        IUnitOfWork unitOfWork,
        IDateTimeService dateTimeService,
        ILogger<AuthService> logger)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
        _dateTimeService = dateTimeService;
        _logger = logger;
    }

    public async Task<AuthResponseDto> RegisterAsync(
        RegisterDto dto,
        string ipAddress,
        CancellationToken cancellationToken = default)
    {
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser is not null)
        {
            throw new ValidationException("Email is already registered.");
        }

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description });
            throw new ValidationException(errors);
        }

        await _userManager.AddToRoleAsync(user, UserRole.User);
        _logger.LogInformation("User {Email} registered successfully from IP {IpAddress}", dto.Email, ipAddress);

        return await GenerateAuthResponseAsync(user, ipAddress, cancellationToken);
    }

    public async Task<AuthResponseDto> LoginAsync(
        LoginDto dto,
        string ipAddress,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email)
            ?? throw new UnauthorizedException("Invalid email or password.");

        var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!passwordValid)
        {
            _logger.LogWarning("Failed login attempt for {Email} from IP {IpAddress}", dto.Email, ipAddress);
            throw new UnauthorizedException("Invalid email or password.");
        }

        _logger.LogInformation("User {Email} logged in from IP {IpAddress}", dto.Email, ipAddress);
        return await GenerateAuthResponseAsync(user, ipAddress, cancellationToken);
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(
        RefreshTokenDto dto,
        string ipAddress,
        CancellationToken cancellationToken = default)
    {
        var principal = GetPrincipalFromExpiredToken(dto.AccessToken);
        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedException("Invalid access token.");

        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new UnauthorizedException("User not found.");

        var refreshToken = await _tokenService.GetRefreshTokenAsync(dto.RefreshToken, cancellationToken)
            ?? throw new UnauthorizedException("Invalid refresh token.");

        if (refreshToken.UserId != userId || !refreshToken.IsActive)
        {
            throw new UnauthorizedException("Invalid refresh token.");
        }

        var newRefreshToken = _tokenService.GenerateRefreshToken(ipAddress);
        await _tokenService.RevokeRefreshTokenAsync(refreshToken, ipAddress, newRefreshToken.Token, cancellationToken);

        user.RefreshTokens.Add(newRefreshToken);
        await _userManager.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _tokenService.GenerateAccessToken(user, roles);

        _logger.LogInformation("Refresh token rotated for user {Email} from IP {IpAddress}", user.Email, ipAddress);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken.Token,
            AccessTokenExpiresOn = _dateTimeService.UtcNow.AddMinutes(15),
            Email = user.Email ?? string.Empty,
            Roles = roles
        };
    }

    public async Task LogoutAsync(
        LogoutDto dto,
        string ipAddress,
        CancellationToken cancellationToken = default)
    {
        var refreshToken = await _tokenService.GetRefreshTokenAsync(dto.RefreshToken, cancellationToken);
        if (refreshToken is null || !refreshToken.IsActive)
        {
            return;
        }

        await _tokenService.RevokeRefreshTokenAsync(refreshToken, ipAddress, cancellationToken: cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User {UserId} logged out from IP {IpAddress}", refreshToken.UserId, ipAddress);
    }

    private async Task<AuthResponseDto> GenerateAuthResponseAsync(
        ApplicationUser user,
        string ipAddress,
        CancellationToken cancellationToken)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _tokenService.GenerateAccessToken(user, roles);
        var refreshToken = _tokenService.GenerateRefreshToken(ipAddress);

        user.RefreshTokens.Add(refreshToken);
        await _userManager.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            AccessTokenExpiresOn = _dateTimeService.UtcNow.AddMinutes(15),
            Email = user.Email ?? string.Empty,
            Roles = roles
        };
    }

    private static ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwtToken = tokenHandler.ReadJwtToken(token);
        var identity = new ClaimsIdentity(jwtToken.Claims, "Bearer");
        return new ClaimsPrincipal(identity);
    }
}
