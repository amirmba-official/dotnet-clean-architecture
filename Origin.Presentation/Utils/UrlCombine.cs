namespace Origin.Presentation.Utils;

public static class UrlCombine
{
    public static string Combine(string schema = "https", params string[] values)
        => $"{schema}://" + string.Join('/', values);
}
