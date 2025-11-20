namespace ProductManagement.Middlewares;

public class CorrelationMiddleware
{
    private readonly RequestDelegate next;
    private readonly ILogger<CorrelationMiddleware> logger;
    public const string CorrelationIdHeaderName = "CorrelationID";

    public CorrelationMiddleware(RequestDelegate next, ILogger<CorrelationMiddleware> logger)
    {
        this.next = next;
        this.logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId =!context.Response.Headers.ContainsKey(CorrelationIdHeaderName)
            ? Guid.NewGuid().ToString("N").Substring(0, 8):
            context.Request.Headers[CorrelationIdHeaderName].ToString();
        // Add the correlation ID to the response headers.
        // This allows the client to see the ID for its request.
        context.Response.OnStarting(() =>
            {
                if (!context.Response.Headers.ContainsKey(CorrelationIdHeaderName))
                {
                    context.Response.Headers.Append(CorrelationIdHeaderName, correlationId);
                }

                return Task.CompletedTask;
            });
        using (logger.BeginScope("{@CorrelationId}", correlationId))
        {
            // Pass control to the next middleware in the pipeline.
            await next(context);
        }
    }
}