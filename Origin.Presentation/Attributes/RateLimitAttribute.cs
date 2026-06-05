using System;

namespace Origin.Presentation.Attributes;

[AttributeUsage(AttributeTargets.Method)]
public class RateLimitAttribute : Attribute
{
    public int Limit { get; }
    public int Seconds { get; }

    public RateLimitAttribute(int limit, int seconds)
    {
        Limit = limit;
        Seconds = seconds;
    }
}
