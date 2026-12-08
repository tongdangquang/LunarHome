using LunarHome.Core.Enums;
using LunarHome.Core.Models;

namespace LunarHome.Core.Services;

/// <summary>Display-ready strings and flags for the Android widget. Pure logic, unit-testable.</summary>
public sealed record WidgetContent(
    DateOnly Date,
    string LunarDay,
    string? LunarMonth,
    string? Gregorian,
    string? Weekday,
    string? CanChiDay,
    string? CanChiMonthYear,
    string? CanChiShort,
    string? SolarTerm,
    string? Event,
    bool ShowMoon,
    MoonPhaseKind MoonKind,
    double MoonIllumination,
    bool IsSpecialLunarDay);

public static class WidgetContentBuilder
{
    public static WidgetContent Build(DayInfo day, AppSettings s)
    {
        var l = day.Lunar;
        string? canChiMonthYear = s.ShowCanChi
            ? $"Tháng {day.MonthCanChi} · Năm {day.YearCanChi}"
            : null;

        var ev = day.Events.OrderBy(e => e.Kind).FirstOrDefault();
        return new WidgetContent(
            Date: day.Solar,
            LunarDay: l.Day.ToString(),
            LunarMonth: s.ShowLunarMonth ? VietnameseText.LunarMonth(l, s.LunarFormat) : null,
            Gregorian: s.ShowGregorianDate ? VietnameseText.Gregorian(day.Solar, s.GregorianFormat) : null,
            Weekday: s.ShowWeekday ? VietnameseText.Weekday(day.Weekday) : null,
            CanChiDay: s.ShowCanChi ? $"Ngày {day.DayCanChi}" : null,
            CanChiMonthYear: canChiMonthYear,
            CanChiShort: s.ShowCanChi ? $"{day.DayCanChi} · {day.MonthCanChi} · {day.YearCanChi}" : null,
            SolarTerm: s.ShowSolarTerm && day.SolarTerm is { } t ? $"Tiết {t.Name}" : null,
            Event: s.ShowSolarTerm ? ev?.Name : null,
            ShowMoon: s.ShowMoonPhase,
            MoonKind: day.Moon.Kind,
            MoonIllumination: day.Moon.Illumination,
            IsSpecialLunarDay: l.IsFirstDay || l.IsFullMoonDay);
    }
}


