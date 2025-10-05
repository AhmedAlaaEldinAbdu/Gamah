namespace GradeX.Api.Middlewares;
public class AllowSpecificOriginsMiddleware
{
    private readonly RequestDelegate _next;

    public AllowSpecificOriginsMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();

        context.Response.OnStarting(() =>
        {
            var origin = context.Request.Headers["Origin"].FirstOrDefault();
            if (allowedOrigins.Contains(origin))
            {
                context.Response.Headers["Access-Control-Allow-Origin"] = origin;
                context.Response.Headers["Access-Control-Allow-Methods"] = "GET, POST, PUT, DELETE, OPTIONS";
                context.Response.Headers["Access-Control-Allow-Headers"] = "Content-Type, Authorization";
            }

            return Task.CompletedTask;
        });

        if (context.Request.Method == "OPTIONS")
        {
            context.Response.StatusCode = 204; // No Content
            return;
        }

        await _next(context); // Call the next middleware in the pipeline
    }
}