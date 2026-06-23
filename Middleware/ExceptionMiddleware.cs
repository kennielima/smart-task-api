using System.Net;
using System.Text.Json;

namespace aspnet.Middleware;

public class ExceptionMiddleware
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
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }
    private static Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var response = new
        {
            StatusCode = 500,
            message = "An unexpected error occurred"
        };
        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}


//.NET8+
// public class GlobalExceptionHandler : IExceptionHandler
// {
//     private readonly ILogger<GlobalExceptionHandler> _logger;

//     public GlobalExceptionHandler(
//         ILogger<GlobalExceptionHandler> logger)
//     {
//         _logger = logger;
//     }

//     public async ValueTask<bool> TryHandleAsync(
//         HttpContext context,
//         Exception exception,
//         CancellationToken cancellationToken)
//     {
//         _logger.LogError(exception, exception.Message);

//         context.Response.StatusCode = 500;

//         await context.Response.WriteAsJsonAsync(
//             new
//             {
//                 Error = "Internal Server Error"
//             },
//             cancellationToken);

//         return true;
//     }
// }
