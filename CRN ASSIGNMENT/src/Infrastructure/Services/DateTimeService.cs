using Application.Interfaces.Services;

namespace Infrastructure.Services;

/// <summary>
/// Provides UTC date/time for audit fields.
/// </summary>
public class DateTimeService : IDateTimeService
{
    public DateTime UtcNow => DateTime.UtcNow;
}
