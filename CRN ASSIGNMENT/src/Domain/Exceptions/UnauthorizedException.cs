namespace Domain.Exceptions;

/// <summary>
/// Thrown when authentication or authorization fails.
/// </summary>
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message)
    {
    }
}
