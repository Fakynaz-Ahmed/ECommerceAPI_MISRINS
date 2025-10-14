using FluentValidation;

namespace ECommerceAPI.Shared.CustomMiddlewares
{
    public class ExceptionHandlingMiddleware(RequestDelegate _next)
    {
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
               await  _next(httpContext);
            }
            catch(ValidationException ex)
            {
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                httpContext.Response.ContentType = "application/json";

                var errors = ex.Errors
                               .GroupBy(e => e.PropertyName)
                               .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
                await httpContext.Response.WriteAsJsonAsync(new
                {
                    message = "Validation Failed",
                    errors
                });
            }
            catch (Exception ex)
            {
                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                httpContext.Response.ContentType = "application/json";
                await httpContext.Response.WriteAsJsonAsync(new
                {
                    message = "An unexpected error occurred.",
                    error = ex.Message
                });
            }
        }
    }
}
