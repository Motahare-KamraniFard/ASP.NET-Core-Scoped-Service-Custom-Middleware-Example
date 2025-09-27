namespace ScopedMiddlewareSample.Services
{
    public class MyMiddleware
    {
        private readonly RequestDelegate _next;

        public MyMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IRequestIdService requestIdService)
        {
            var response = requestIdService.GetRequestId();
            context.Response.Headers.Add("X-Request-Id", response);
            await _next(context);
        }
    }
}
