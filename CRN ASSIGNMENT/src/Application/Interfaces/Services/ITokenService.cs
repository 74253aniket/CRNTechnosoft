using Domain.Entities;

namespace Application.Interfaces.Services;

/// <summary>
/// JWT and refresh token generation contract.
/// </summary>
public interface ITokenService
{
    string GenerateAccessToken(ApplicationUser user, IList<string> roles);
    RefreshToken GenerateRefreshToken(string ipAddress);
    Task<RefreshToken?> GetRefreshTokenAsync(string token, CancellationToken cancellationToken = default);
    Task RevokeRefreshTokenAsync(RefreshToken token, string ipAddress, string? replacedByToken = null, CancellationToken cancellationToken = default);
}
