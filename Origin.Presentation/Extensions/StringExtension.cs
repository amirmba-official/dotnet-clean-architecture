namespace Origin.Presentation.Extensions;

public static class StringExtension
{
    public static TEnum? GetEnumFromString<TEnum>(this string value)
        where TEnum : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        if (Enum.TryParse<TEnum>(value, ignoreCase: true, out var result)
            && Enum.IsDefined(typeof(TEnum), result))
        {
            return result;
        }

        return null;
    }
}
