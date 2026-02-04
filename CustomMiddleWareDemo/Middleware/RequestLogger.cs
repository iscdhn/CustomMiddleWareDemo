using System.Diagnostics;

namespace CustomMiddleWareDemo.Middleware
{
    public class RequestLogger
    {
        private readonly RequestDelegate _next;
        public RequestLogger(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Console.WriteLine("--Request Started--");
            Console.WriteLine($"Method:{context.Request.Method}");
            Console.WriteLine($"Path:{context.Request.Path}");
            await _next(context);
            stopwatch.Stop();
            Console.WriteLine($"Response Status Code:{context.Response.StatusCode}");
            Console.WriteLine($"Response Time Taken:{stopwatch.ElapsedMilliseconds}");
            Console.WriteLine("--Request Ended--");
        }
    }
}
