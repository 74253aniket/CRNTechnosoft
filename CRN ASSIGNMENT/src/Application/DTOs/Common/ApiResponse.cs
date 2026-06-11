namespace Application.DTOs.Common;

/// <summary>
/// Standard API response wrapper for successful operations.
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public string? CorrelationId { get; set; }

    public static ApiResponse<T> Ok(T data, string message = "Request completed successfully.", string? correlationId = null) =>
        new() { Success = true, Message = message, Data = data, CorrelationId = correlationId };

    public static ApiResponse<T> Fail(string message, string? correlationId = null) =>
        new() { Success = false, Message = message, CorrelationId = correlationId };
}
