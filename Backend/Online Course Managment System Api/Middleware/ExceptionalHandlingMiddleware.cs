namespace Online_Course_Managment_System_Api.Middleware
{
    public class ExceptionalHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionalHandlingMiddleware> _logger;

        public ExceptionalHandlingMiddleware(RequestDelegate next,ILogger<ExceptionalHandlingMiddleware> logger)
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
            catch(Exception ex)
            {
                _logger.LogError(ex, "Unhandle Exception occured.");
                await HandleExceptionAsync(context, ex);
            }
        }

        public static Task HandleExceptionAsync(HttpContext context,Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            var correlationId = context.Items["CorrelationId"]?.ToString();
            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Message = "An unexpected error occured.",
                CorrelationId = correlationId
            };
            return context.Response.WriteAsJsonAsync(response);
        }
    }
}
