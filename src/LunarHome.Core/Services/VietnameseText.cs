using LunarHome.Core.Enums;
using LunarHome.Core.Models;

namespace LunarHome.Core.Services;

/// <summary>Vietnamese display strings shared by the app UI and the Android widget.</summary>
public static class VietnameseText
{
    private static readonly string[] Weekdays =
        { "Chủ nhật", "Thứ hai", "Thứ ba", "Thứ tư", "Thứ năm", "Thứ sáu", "Thứ bảy" };

    private static readonly string[] LunarMonthNames =
        { "Giêng", "Hai", "Ba", "Tư", "Năm", "Sáu", "Bảy", "Tám", "Chín", "Mười", "Mười Một", "Chạp" };

    public static string Weekday(DayOfWeek d) => Weekdays[(int)d];

    public static string LunarMonth(LunarDate l, LunarDateFormat format)
    {
        string name = format == LunarDateFormat.MonthName ? LunarMonthNames[l.Month - 1] : l.Month.ToString();
        return $"Tháng {name}{(l.IsLeapMonth ? " nhuận" : "")}";
    }

    public static string Gregorian(DateOnly d, GregorianDateFormat format) => format switch
    {
        GregorianDateFormat.Numeric => $"{d.Day:00}/{d.Month:00}/{d.Year}",
        GregorianDateFormat.Long => $"{d.Day} tháng {d.Month}, {d.Year}",
        _ => $"{d.Day} tháng {d.Month}",
    };

    public static string LunarMonthLength(int days) => days == 30 ? "đủ (30 ngày)" : "thiếu (29 ngày)";
}
