using System.IO;
using System.Text;

namespace Online_Course_Managment_System_Api.Middleware
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

        public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Use existing correlation ID or create new one
            var correlationId = context.Items["CorrelationId"]?.ToString() ?? Guid.NewGuid().ToString();
            context.Items["CorrelationId"] = correlationId;

            var startTime = DateTime.UtcNow;

            //Log incoming request
            _logger.LogInformation("[{CorrelationId}] Request : {Method} {Path} {QueryString} from {RemoteIp}",
                correlationId,
                context.Request.Method,
                context.Request.Path,
                context.Request.QueryString,
                context.Connection.RemoteIpAddress
                );


            //Log request headers (sensitive headers excluded)
            LogRequestHeaders(context, correlationId);

            //Capture resnse
            var originalBodyStream = context.Response.Body;
            var responseBodyStream = new MemoryStream();
            context.Response.Body = responseBodyStream;

            try
            {
                await _next(context);
                var duration = DateTime.UtcNow - startTime;


                //Log response
                _logger.LogInformation("[{CorrelationId}] Response : {StatusCode} in {Duration}ms",
                    correlationId,
                    context.Response.StatusCode,
                    duration.TotalMilliseconds);


                //Log response body for errors
                if (context.Response.StatusCode >= 400)
                {
                    await LogResponseBodyAsync(responseBodyStream, correlationId);
                }
            }
            catch (Exception ex)
            {
                var duration = DateTime.UtcNow - startTime;
                _logger.LogError(ex, "[{CorrelationId}] Request failed after {Duration}ms: {Message}",
                    correlationId, duration.TotalMilliseconds, ex.Message);
                throw;
            }
            finally
            {

                //copy response back to original stream
                responseBodyStream.Seek(0, SeekOrigin.Begin);
                await responseBodyStream.CopyToAsync(originalBodyStream);
                context.Response.Body = originalBodyStream;
                await responseBodyStream.DisposeAsync();
            }
        }


        private void LogRequestHeaders(HttpContext context, string correlationId)
        {
            var headers = new Dictionary<string, string>();

            foreach (var header in context.Request.Headers)
            {
                if (!IsSensitiveHeader(header.Key))
                {
                    headers[header.Key] = header.Value.ToString();
                }
            }

            if (headers.Any())
            {
                _logger.LogDebug("[{CorrelationId}] Request headers: {@Headers}", correlationId, headers);
            }
        }
        private async Task LogResponseBodyAsync(MemoryStream responseStream, string correlationId)
        {
            try
            {
                responseStream.Seek(0, SeekOrigin.Begin);
                using var reader = new StreamReader(responseStream, Encoding.UTF8);
                var responseBody = await reader.ReadToEndAsync();
                responseStream.Seek(0, SeekOrigin.Begin);

                //Truncate Large responses
                if (responseBody.Length > 1000)
                {
                    responseBody = responseBody.Substring(0, Math.Min(responseBody.Length, 1000)) + "...[truncated]";

                }

                _logger.LogWarning("[{CorrelationId}] Error response body:{Body}", correlationId, responseBody);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[{CorrelationId}] failed to log response body", correlationId);
            }
        }

        private static bool IsSensitiveHeader(string headerName)
        {
            var sensitiveHeaders = new[] { "authorization", "cookie", "x-api-key", "x-auth-token" };
            return sensitiveHeaders.Contains(headerName.ToLower());
        }
    }
}
