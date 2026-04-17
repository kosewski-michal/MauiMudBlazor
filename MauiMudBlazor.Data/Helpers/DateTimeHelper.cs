namespace MauiMudBlazor.Data.Helpers;

public static class DateTimeHelper
{
    public static DateTime? ToUtc(DateTime? localDateTime)
    {
        if (!localDateTime.HasValue)
            return null;

        return localDateTime.Value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(localDateTime.Value, DateTimeKind.Local).ToUniversalTime()
            : localDateTime.Value.ToUniversalTime();
    }

    public static (DateTime utcStart, DateTime utcEnd) GetUtcRangeForLocalMonth(int year, int month)
    {
        var monthStartLocal = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Unspecified);
        var monthEndLocal = monthStartLocal.AddMonths(1);

        var utcStart = TimeZoneInfo.ConvertTimeToUtc(monthStartLocal, TimeZoneInfo.Local);
        var utcEnd = TimeZoneInfo.ConvertTimeToUtc(monthEndLocal, TimeZoneInfo.Local);

        return (utcStart, utcEnd);
    }

    public static (DateTime utcStart, DateTime utcEnd) GetUtcRangeForLocalDay(DateTime localDay)
    {
        var dayStartLocal = new DateTime(localDay.Year, localDay.Month, localDay.Day, 0, 0, 0, DateTimeKind.Unspecified);
        var dayEndLocal = dayStartLocal.AddDays(1);

        var utcStart = TimeZoneInfo.ConvertTimeToUtc(dayStartLocal, TimeZoneInfo.Local);
        var utcEnd = TimeZoneInfo.ConvertTimeToUtc(dayEndLocal, TimeZoneInfo.Local);

        return (utcStart, utcEnd);
    }

    public static DateTime ToUtc(DateTime localDateTime)
    {
        return localDateTime.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(localDateTime, DateTimeKind.Local).ToUniversalTime()
            : localDateTime.ToUniversalTime();
    }
}
