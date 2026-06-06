using System;
using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SecureApp.API.Models;
using SecureApp.Application.Common.Exceptions;

namespace SecureApp.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred during request execution.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var statusCode = (int)HttpStatusCode.InternalServerError;
        var message = "An internal server error occurred.";
        var errors = new List<string>();

        switch (exception)
        {
            case ValidationException valEx:
                statusCode = (int)HttpStatusCode.BadRequest;
                message = "Validation failures occurred.";
                foreach (var (field, fieldErrors) in valEx.Errors)
                {
                    foreach (var err in fieldErrors)
                    {
                        errors.Add($"{field}: {err}");
                    }
                }
                break;

            case NotFoundException nfEx:
                statusCode = (int)HttpStatusCode.NotFound;
                message = nfEx.Message;
                errors.Add(nfEx.Message);
                break;

            case UnauthorizedException unEx:
                statusCode = (int)HttpStatusCode.Unauthorized;
                message = unEx.Message;
                errors.Add(unEx.Message);
                break;

            case UnauthorizedAccessException uaEx:
                statusCode = (int)HttpStatusCode.Unauthorized;
                message = uaEx.Message;
                errors.Add(uaEx.Message);
                break;

            default:
                if (_env.IsDevelopment())
                {
                    message = exception.Message;
                    errors.Add(exception.StackTrace ?? string.Empty);
                }
                else
                {
                    errors.Add("Please check application logs or contact support.");
                }
                break;
        }

        context.Response.StatusCode = statusCode;

        var responseEnvelope = ApiResponse<object>.CreateFailure(errors, message, statusCode);

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var jsonResponse = JsonSerializer.Serialize(responseEnvelope, jsonOptions);
        return context.Response.WriteAsync(jsonResponse);
    }
}
