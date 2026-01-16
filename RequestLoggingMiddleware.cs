using Microsoft.AspNetCore.Http;
using System.Diagnostics;
using System.Threading.Tasks;

namespace MyApi.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            Console.WriteLine($"Incoming request: {context.Request.Method} {context.Request.Path}");
            
            await _next(context);

            stopwatch.Stop();
            Console.WriteLine($"Request completed in {stopwatch.ElapsedMilliseconds} ms");
        }
    }
}
