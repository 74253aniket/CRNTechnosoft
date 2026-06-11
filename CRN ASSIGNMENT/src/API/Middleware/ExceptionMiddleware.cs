using Application.DTOs.Common;
using Domain.Exceptions;
using System.Net;
using System.Text.Json;

namespace API.Middleware;

/// <summary>
/// Global exception handler returning consistent error responses.
/// </summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred. TraceId: {TraceId}", context.TraceIdentifier);
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var correlationId = context.Items[CorrelationIdConstants.ItemName]?.ToString();
        var (statusCode, message, errors) = MapException(exception);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new ApiErrorResponse
        {
            Success = false,
            Message = message,
            Errors = errors,
            CorrelationId = correlationId,
            TraceId = context.TraceIdentifier
        };

        if (_environment.IsDevelopment() && exception is not (NotFoundException or ValidationException or UnauthorizedException or BusinessException))
        {
            response.Message = exception.Message;
        }

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
    }

    private static (HttpStatusCode StatusCode, string Message, IDictionary<string, string[]>? Errors) MapException(Exception exception)
    {
        return exception switch
        {
            NotFoundException notFound => (HttpStatusCode.NotFound, notFound.Message, null),
            ValidationException validation => (HttpStatusCode.BadRequest, validation.Message, validation.Errors),
            UnauthorizedException unauthorized => (HttpStatusCode.Unauthorized, unauthorized.Message, null),
            BusinessException business => (HttpStatusCode.BadRequest, business.Message, null),
            _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred.", null)
        };
    }
}
