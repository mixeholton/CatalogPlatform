using System.Net;
using System.Text.Json;
using Catalog.Application.Auth;
using Catalog.Domain.Common;
using FluentValidation;

namespace Catalog.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        => (_next, _logger) = (next, logger);

    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await _next(ctx);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled error processing {Path}", ctx.Request.Path);
            await WriteProblemAsync(ctx, ex);
        }
    }

    private static async Task WriteProblemAsync(HttpContext ctx, Exception ex)
    {
        var (status, title) = ex switch
        {
            ValidationException        => (HttpStatusCode.BadRequest,           "One or more validation errors occurred."),
            DomainException            => (HttpStatusCode.BadRequest,           "Domain rule violation."),
            AuthException              => (HttpStatusCode.Unauthorized,         "Authentication failed."),
            KeyNotFoundException       => (HttpStatusCode.NotFound,             "Resource not found."),
            UnauthorizedAccessException=> (HttpStatusCode.Forbidden,            "Access denied."),
            _                          => (HttpStatusCode.InternalServerError,  "An unexpected error occurred.")
        };

        ctx.Response.StatusCode = (int)status;
        ctx.Response.ContentType = "application/problem+json";

        var problem = new
        {
            type   = $"https://httpstatuses.io/{(int)status}",
            title,
            status = (int)status,
            detail = ex.Message,
            instance = ctx.Request.Path.Value,
            errors = ex is ValidationException ve
                ? ve.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())
                : null
        };

        var json = JsonSerializer.Serialize(problem, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        });

        await ctx.Response.WriteAsync(json);
    }
}
