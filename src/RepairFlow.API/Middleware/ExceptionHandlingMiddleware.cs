using Microsoft.AspNetCore.Mvc;
using RepairFlow.Application.Exceptions;
using RepairFlow.Domain.Exceptions;

namespace RepairFlow.API.Middleware;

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
        catch (NotFoundException ex)
        {
            await Write(context, StatusCodes.Status404NotFound, "Not Found", ex.Message);
        }
        catch (BusinessRuleException ex)
        {
            await Write(context, StatusCodes.Status409Conflict, "Business Rule Violation", ex.Message);
        }
        catch (DomainRuleException ex)
        {
            await Write(context, StatusCodes.Status409Conflict, "Business Rule Violation", ex.Message);
        }
        catch (ForbiddenException ex)
        {
            await Write(context, StatusCodes.Status403Forbidden, "Forbidden", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await Write(context, StatusCodes.Status500InternalServerError,
                "Server Error", "An unexpected error occurred.");
        }
    }

    private static Task Write(HttpContext context, int status, string title, string detail)
    {
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail
        });
    }
}