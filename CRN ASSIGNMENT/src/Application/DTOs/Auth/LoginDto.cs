namespace Application.DTOs.Auth;

/// <summary>
/// User login request model.
/// </summary>
public class LoginDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
