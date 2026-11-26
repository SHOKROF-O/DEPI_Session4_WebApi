namespace DEPI_Session4_WebApi.Middleware
{
    // IMiddleware style => it is registered in DI (AddTransient) so it can take scoped services
    public sealed class RequestIdHeaderMiddleware(ILogger<RequestIdHeaderMiddleware> logger) : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var requestId = context.TraceIdentifier;
            context.Response.Headers["X-Request-Id"] = requestId;

            logger.LogDebug("Assigned request ID {RequestId} to {Method} {Path}",
                requestId, context.Request.Method, context.Request.Path);

            await next(context);
        }
    }
}
