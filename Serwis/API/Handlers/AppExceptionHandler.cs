using System.Text.Json;
using DAL.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace API.Handlers;

public class AppExceptionHandler(ProblemDetailsFactory problemDetailsFactory) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        (int statusCode, string message) = exception switch
        {
            BadRequestException badRequestException => (400, badRequestException.Message),
            UnauthorizedAccessException unauthorizedAccessException => (401, "Unauthorized"),
            ForbidException forbidRequestException => (403, "Access forbidden"),
            NotFoundException notFoundException => (404, notFoundException.Message),
            _ => (500, exception.Message)
        };

        var problem = problemDetailsFactory.CreateProblemDetails(httpContext, statusCode);
        problem.Instance = httpContext.Request.Path;
        problem.Detail = message;
        
        httpContext.Response.StatusCode = statusCode;
        httpContext.Response.Headers["Content-Type"] = "application/problem+json";
        var response = new ObjectResult(problem);
        
        await httpContext.Response.WriteAsync(JsonSerializer.Serialize(response.Value));
        
        return true;
    }
}