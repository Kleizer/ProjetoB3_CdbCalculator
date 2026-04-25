using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Text.Json;

namespace CdbCalculator.Api.Middlewares
{
    public sealed class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred");

                await HandleExceptionAsync(context, ex).ConfigureAwait(false);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            ProblemDetails response;

            switch (exception)
            {
                case ValidationException validationException:
                    {
                        var errors = validationException.Errors
                            .GroupBy(e => e.PropertyName)
                            .ToDictionary(
                                g => g.Key,
                                g => g.Select(e => e.ErrorMessage).ToArray()
                            );

                        var validationProblem = new ValidationProblemDetails(errors)
                        {
                            Title = "Validation error",
                            Status = StatusCodes.Status400BadRequest
                        };

                        validationProblem.Extensions["errors"] = errors;

                        response = validationProblem;

                        break;
                    }

                case ArgumentException:
                    response = new ProblemDetails
                    {
                        Title = "Invalid request",
                        Detail = exception.Message,
                        Status = (int)HttpStatusCode.BadRequest
                    };
                    break;

                case InvalidOperationException:
                    response = new ProblemDetails
                    {
                        Title = "Business rule violation",
                        Detail = exception.Message,
                        Status = (int)HttpStatusCode.BadRequest
                    };
                    break;

                default:
                    response = new ProblemDetails
                    {
                        Title = "Internal server error",
                        Detail = "An unexpected error occurred.",
                        Status = (int)HttpStatusCode.InternalServerError
                    };
                    break;
            }

            context.Response.StatusCode = response.Status ?? 500;

            await context.Response.WriteAsJsonAsync(response).ConfigureAwait(false);
        }
    }
}