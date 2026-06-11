namespace Domain.Exceptions;

/// <summary>
/// Thrown when a business rule is violated.
/// </summary>
public class BusinessException : Exception
{
    public BusinessException(string message) : base(message)
    {
    }
}
