using Application.DTOs.Auth;

namespace Application.Interfaces.Services;

/// <summary>
/// Authentication and authorization business logic contract.
/// </summary>
public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto, string ipAddress, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> LoginAsync(LoginDto dto, string ipAddress, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto, string ipAddress, CancellationToken cancellationToken = default);
    Task LogoutAsync(LogoutDto dto, string ipAddress, CancellationToken cancellationToken = default);
}
