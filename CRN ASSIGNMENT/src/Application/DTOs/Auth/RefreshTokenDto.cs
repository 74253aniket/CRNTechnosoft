namespace Application.DTOs.Auth;

/// <summary>
/// Refresh token request model.
/// </summary>
public class RefreshTokenDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}
