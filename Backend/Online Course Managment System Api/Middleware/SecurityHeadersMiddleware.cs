namespace Online_Course_Managment_System_Api.Middleware
{
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;
       
        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var headers = context.Response.Headers;

            // prevent MIME sniffing
            headers["X-Content-Type-Options"] = "nosniff";


            // prevent clickjacking
            headers["X-Frame-Options"] = "DENY";

            // Enable XSS Protection
            headers["X-XSS-Protection"] = "1; mode=block";

             
            // Control referrer info
            headers["Referrer-Policy"] = "no-referrer";


            // strict HTTPS (only works over HTTPS)
            headers["Strict-Transport-Security"] = "max-age=31536000;includeSubDomains";

            // Content Security Policy (basic safe version)
            headers["Content-Security-policy"] =
                "default-src 'self'; " +
                "object-src 'none' ; " +
                "frame-ancestors 'none' ; " +
                "base-uri 'self' ; ";

            // Permissions Policy (disable dangerous browser features)
            headers["Permissions-Policy"] =
                "camera=(), microphone=(),geolocation=()";

            // Prevent Caching sensitive data
            headers["Cache-Control"] = 
                "no-store,no-cache, must-revalidate";

            headers["pragma"] = "no-cache";
            headers["Expires"] = "0";

            //Remove server information
            headers.Remove("Server");

            await _next(context);
        }
    }
}
