namespace ExpressionCalculator.Api.Middleware;

using ExpressionCalculator.Api.Exceptions;
using ExpressionCalculator.Api.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

/// <summary>
/// Middleware for centralized exception handling.
/// Catches exceptions and returns appropriate HTTP responses with error details.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExceptionHandlingMiddleware"/> class.
    /// </summary>
    /// <param name="next">The next middleware in the pipeline.</param>
    /// <param name="logger">The logger instance.</param>
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Invokes the middleware to handle exceptions.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = new ErrorResponse { Message = "An error occurred." };

        if (exception is ExpressionEvaluationException evaluationEx)
        {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            response.Message = evaluationEx.Message;
            response.ErrorCode = "INVALID_EXPRESSION";
        }
        else if (exception is ArgumentException argEx)
        {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            response.Message = argEx.Message;
            response.ErrorCode = "INVALID_ARGUMENT";
        }
        else if (exception is ArgumentNullException nullEx)
        {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            response.Message = nullEx.Message ?? "Required parameter is null.";
            response.ErrorCode = "NULL_ARGUMENT";
        }
        else
        {
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            response.Message = "An internal server error occurred.";
            response.ErrorCode = "INTERNAL_ERROR";
            response.Details = exception.Message;
        }

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        return context.Response.WriteAsJsonAsync(response, options);
    }
}
