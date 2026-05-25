using System.Net;
using System.Text.Json;
using FluentValidation;
using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.Exceptions;

namespace MultiVendorECommerce.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var traceId = context.TraceIdentifier;
        ApiResponse response = exception switch
        {
            NotFoundException notFound => ApiResponse.Fail(notFound.Message),
            BadRequestException badRequest => ApiResponse.Fail(badRequest.Message, badRequest.Errors),
            UnauthorizedException unauthorized => ApiResponse.Fail(unauthorized.Message),
            ValidationException validation => ApiResponse.Fail(
                "Validation failed.",
                validation.Errors.Select(e => e.ErrorMessage)),
            _ => ApiResponse.Fail("An unexpected error occurred.")
        };
        response.TraceId = traceId;

        var statusCode = exception switch
        {
            NotFoundException => HttpStatusCode.NotFound,
            BadRequestException => HttpStatusCode.BadRequest,
            UnauthorizedException => HttpStatusCode.Unauthorized,
            ValidationException => HttpStatusCode.BadRequest,
            _ => HttpStatusCode.InternalServerError
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
    }
}
