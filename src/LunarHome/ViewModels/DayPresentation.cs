using LunarHome.Core.Enums;
using LunarHome.Core.Models;
using LunarHome.Core.Services;

namespace LunarHome.ViewModels;

/// <summary>Presentation strings for one day, shared by the calendar summary card and the detail page.</summary>
public sealed record DayPresentation(
    DayInfo Day,
    string LunarDay,
    string LunarMonthLine,
    string SolarLine,
    string WeekdayLine,
    string DayCanChi,
    string MonthCanChi,
    string YearCanChi,
    string LunarFullLine,
    string? SolarTermLine,
    string MoonLine,
    string? EventLine,
    string MoonShort)
{
    public bool HasEvent => EventLine is not null;
    public string SolarTermDisplay => SolarTermLine ?? "Không có tiết khí mới";
    public string LunarMonthName => VietnameseText.LunarMonth(Day.Lunar, LunarDateFormat.MonthName);
    public string LunarYearLine => $"năm {YearCanChi}";

    public static DayPresentation From(DayInfo d)
    {
        var l = d.Lunar;
        string monthName = VietnameseText.LunarMonth(l, LunarDateFormat.MonthName);
        var events = d.Events.OrderBy(e => e.Kind).Select(e => e.Name).ToArray();
        return new DayPresentation(
            d,
            l.Day.ToString(),
            $"{monthName} · {d.YearCanChi}",
            VietnameseText.Gregorian(d.Solar, GregorianDateFormat.Long),
            VietnameseText.Weekday(d.Weekday),
            d.DayCanChi.ToString(),
            d.MonthCanChi.ToString(),
            d.YearCanChi.ToString(),
            $"{l.Day} t{monthName[1..]} năm {d.YearCanChi}", // "Tháng Mười Một" -> "tháng Mười Một"
            d.SolarTerm is { } t ? $"Bắt đầu tiết {t.Name}" : null,
            $"{d.Moon.Name} · {d.Moon.Illumination:P0}",
            events.Length > 0 ? string.Join(" · ", events) : null,
            d.Moon.Name);
    }
}

/// <summary>One cell of the monthly grid.</summary>
public sealed partial class DayCellViewModel : CommunityToolkit.Mvvm.ComponentModel.ObservableObject
{
    public DayInfo Info { get; }
    public string SolarText { get; }
    public string LunarText { get; }
    public bool IsToday { get; }
    public bool IsOtherMonth { get; }
    public bool IsSpecialLunar { get; }
    public bool IsHoliday { get; }
    public bool HasEvent { get; }
    public bool IsSunday { get; }
    public double EventDotOpacity => HasEvent ? 1 : 0;

    [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty]
    private bool _isSelected;

    public DayCellViewModel(DayInfo info, bool isToday, bool isOtherMonth)
    {
        Info = info;
        SolarText = info.Solar.Day.ToString();
        var l = info.Lunar;
        // First lunar day shows the month ("1/11"), other days just the day number.
        LunarText = l.Day == 1 ? $"{l.Day}/{l.Month}{(l.IsLeapMonth ? "n" : "")}" : l.Day.ToString();
        IsToday = isToday;
        IsOtherMonth = isOtherMonth;
        IsSpecialLunar = l.Day == 1 || l.Day == 15;
        IsHoliday = info.IsPublicHoliday;
        HasEvent = info.Events.Count > 0;
        IsSunday = info.Weekday == DayOfWeek.Sunday;
    }
}



