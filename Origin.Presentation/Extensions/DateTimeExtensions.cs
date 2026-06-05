using System;

namespace Origin.Presentation.Extensions;

public static class DateTimeExtensions
{
    public static DateTime GetAsDateTime(this string input, char separator = '/')
    {
        string[] date = input.Split(separator);
        return new DateTime(
            int.Parse(date[0]),
            int.Parse(date[1]),
            int.Parse(date[2]),
            0,
            0,
            0
        );
    }
}
