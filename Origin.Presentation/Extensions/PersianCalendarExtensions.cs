using System;
using System.Globalization;

namespace Origin.Presentation.Extensions;

public static class PersianCalendarExtensions
{
    public static DateTime GetFirstDayOfCurrentMonth(this PersianCalendar persianCalendar)
    {
        var now = DateTime.UtcNow;

        // extract Persian year and month from current date
        int persianYear = persianCalendar.GetYear(now);
        int persianMonth = persianCalendar.GetMonth(now);

        // create first day of this Persian month
        DateTime firstDayOfMonth = persianCalendar.ToDateTime(
            persianYear,
            persianMonth,
            1, // first day
            0, 0, 0, 0
        );

        return firstDayOfMonth;
    }

    public static DateTime GetFirstDayOfCurrentYear(this PersianCalendar persianCalendar)
    {
        var now = DateTime.UtcNow;

        // extract Persian year from current date
        int persianYear = persianCalendar.GetYear(now);

        // first day of Persian year
        DateTime firstDayOfYear = persianCalendar.ToDateTime(
            persianYear,
            1,
            1,
            0, 0, 0, 0
        );


        return firstDayOfYear;
    }

    public static DateTime GetFirstDayOfCurrentWeek(this PersianCalendar persianCalendar)
    {
        DateTime currentDate = DateTime.UtcNow;

        // dayOfWeek from PersianCalendar
        DayOfWeek persianDayOfWeek =
            persianCalendar.GetDayOfWeek(currentDate);

        // calculate difference from Saturday (start of Persian week)
        int diff = (int)persianDayOfWeek - (int)DayOfWeek.Saturday;
        if (diff < 0) diff += 7;

        // return Gregorian DateTime of that Saturday
        return currentDate.AddDays(-diff).Date; // date to remove time part
    }
}
