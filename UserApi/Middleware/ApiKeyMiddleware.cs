namespace UserApi.Middleware;

public sealed class ApiKeyMiddleware
{
    private const string ApiKeyHeaderName = "X-API-Key";
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;

    public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (HttpMethods.IsGet(context.Request.Method)
            && context.Request.Path.StartsWithSegments("/swagger"))
        {
            await _next(context);
            return;
        }

        var expectedApiKey = _configuration["ApiKey"];
        if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var providedApiKey)
            || string.IsNullOrWhiteSpace(expectedApiKey)
            || !string.Equals(providedApiKey.ToString(), expectedApiKey, StringComparison.Ordinal))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "A valid X-API-Key header is required." });
            return;
        }

        await _next(context);
    }
}
