using System.Diagnostics;
namespace WebApplication1.Controllers
{
    public class RequestTimingMiddleware
    {
        private readonly RequestDelegate _next;
        public RequestTimingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine("Request Started");
            var watch = Stopwatch.StartNew();
            await _next.Invoke(context);
            watch.Stop();
            Console.WriteLine($"{context.Request.Path} — {watch.ElapsedMilliseconds} ms");
        }
    }
}
