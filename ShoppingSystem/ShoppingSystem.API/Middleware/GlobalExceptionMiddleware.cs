using FluentValidation;
using ShoppingSystem.BLL.Exceptions;

namespace ShoppingSystem.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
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
                _logger.LogError(
                    ex,
                    "An unhandled exception occurred."
                );

                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context,Exception exception)
        {
            // pattern matching 
            var (statusCode, message) = exception switch
            {
                FluentValidation.ValidationException =>
                    (StatusCodes.Status400BadRequest,
                     "One or more validation errors occurred."),

                NotFoundException =>
                    (StatusCodes.Status404NotFound,
                     exception.Message),

                ConflictException =>
                    (StatusCodes.Status409Conflict,
                     exception.Message),
                
                _ =>
                    (StatusCodes.Status500InternalServerError,
                     "An unexpected error occurred.")
            };

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            object response;

            if (exception is FluentValidation.ValidationException validationException)
            {
                response = new
                {
                    statusCode,
                    message,
                    errors = validationException.Errors
                        .GroupBy(error => error.PropertyName)
                        .ToDictionary(
                            group => group.Key,
                            group => group.Select(error => error.ErrorMessage).ToArray()
                        )
                };
            }
            else
            {
                response = new
                {
                    statusCode,
                    message
                };
            }

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}
