namespace Application.DTOs.Common;

/// <summary>
/// Standard API error response wrapper.
/// </summary>
public class ApiErrorResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public IDictionary<string, string[]>? Errors { get; set; }
    public string? CorrelationId { get; set; }
    public string? TraceId { get; set; }
}
