namespace Application.Interfaces.Services;

/// <summary>
/// Abstraction for current UTC date/time (testable).
/// </summary>
public interface IDateTimeService
{
    DateTime UtcNow { get; }
}
