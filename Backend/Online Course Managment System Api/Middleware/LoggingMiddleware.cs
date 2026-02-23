using System.Diagnostics;

namespace Online_Course_Managment_System_Api.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(RequestDelegate next,ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            _logger.LogInformation("Incoming Request :{method} {url}", context.Request.Method, context.Request.Path);

            var watch = Stopwatch.StartNew();

            await _next(context);

            watch.Stop();

            _logger.LogInformation("Outgoing Response : {statusCode} in {elapsed} ms", context.Response.StatusCode, watch.ElapsedMilliseconds);
        }
    }
}
