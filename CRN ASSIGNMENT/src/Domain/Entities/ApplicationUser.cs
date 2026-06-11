using Microsoft.AspNetCore.Identity;

namespace Domain.Entities;

/// <summary>
/// Application user entity extending ASP.NET Identity.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
