namespace Application.DTOs.Auth;

/// <summary>
/// Logout request model.
/// </summary>
public class LogoutDto
{
    public string RefreshToken { get; set; } = string.Empty;
}
