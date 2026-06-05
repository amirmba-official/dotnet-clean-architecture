using System;

namespace Origin.Presentation.Models.v1;

public abstract class BaseApiResponse
{
    public string? Message { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
    public int StatusCode { get; set; }
}

public abstract class BaseApiResponse<TResult> : BaseApiResponse
{
    public TResult? Result { get; set; }
    public long Total { get; set; } = 0;
}
