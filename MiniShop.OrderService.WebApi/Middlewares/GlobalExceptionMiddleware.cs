using MiniShop.OrderService.WebApi.Modals;

namespace MiniShop.OrderService.WebApi.Middlewares;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    
    public GlobalExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = ex switch
            {
                Business.Exceptions.NotFoundException => StatusCodes.Status404NotFound,
                Business.Exceptions.BadRequestException => StatusCodes.Status400BadRequest,
                Business.Exceptions.ExternalServiceException => StatusCodes.Status503ServiceUnavailable,
                _ => StatusCodes.Status500InternalServerError
            };
            
            var response = new ErrorResponse
            {
                StatusCode = context.Response.StatusCode,
                Message = ex.Message
            };

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}