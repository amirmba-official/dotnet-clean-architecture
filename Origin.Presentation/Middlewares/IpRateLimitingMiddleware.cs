using System;
using Origin.Presentation.Attributes;
using Microsoft.Extensions.Caching.Memory;

namespace Origin.Presentation.Middlewares;

public class IpRateLimitingMiddleware(RequestDelegate next, IMemoryCache cache)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        var rateLimit = endpoint?.Metadata.GetMetadata<RateLimitAttribute>();

        if (rateLimit != null)
        {
            var ip = context.Connection.RemoteIpAddress?.ToString();
            if (string.IsNullOrEmpty(ip))
            {
                await next(context);
                return;
            }

            var key = $"rl:{ip}:{endpoint?.DisplayName}";
            var blockedKey = $"blocked:{ip}:{endpoint?.DisplayName}";

            // Check if blocked
            if (cache.TryGetValue(blockedKey, out _))
            {
                context.Response.StatusCode = 429;
                await context.Response.WriteAsync("Too many requests. Try again in 1 hour.");
                return;
            }

            // Get current count
            var count = cache.GetOrCreate<int>(key, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(rateLimit.Seconds);
                return 0;
            });

            if (count >= rateLimit.Limit)
            {
                // Block this IP for 1 hour
                cache.Set(blockedKey, true, TimeSpan.FromHours(1));
                context.Response.StatusCode = 429;
                await context.Response.WriteAsync("Too many requests. Try again in 1 hour.");
                return;
            }

            cache.Set(key, count + 1, TimeSpan.FromSeconds(rateLimit.Seconds));
        }

        await next(context);
    }
}
