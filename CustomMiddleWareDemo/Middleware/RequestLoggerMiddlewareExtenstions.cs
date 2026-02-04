using System.Runtime.CompilerServices;

namespace CustomMiddleWareDemo.Middleware
{
    public static class RequestLoggerMiddlewareExtenstions
    {
        public static IApplicationBuilder UseRequestLogger(this IApplicationBuilder app)
        {
            return app.UseMiddleware<RequestLogger>();
        }
    }
}
