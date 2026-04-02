using System;

namespace TaskManager.Application.Common.Utilities;

public static class DateExtensions
{
    public static DateTime ToMexicoTime(this DateTime utcDate)
    {
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Mexico_City");
        return TimeZoneInfo.ConvertTimeFromUtc(utcDate, timeZone);
    }
}
