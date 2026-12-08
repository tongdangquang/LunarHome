using LunarHome.Core.Enums;

namespace LunarHome.Core.Models;

/// <summary>User-configurable settings shared by the app and the Android widget.</summary>
public sealed record AppSettings
{
    public bool ShowLunarMonth { get; init; } = true;
    public bool ShowGregorianDate { get; init; } = true;
    public bool ShowWeekday { get; init; } = true;
    public bool ShowCanChi { get; init; } = true;
    public bool ShowMoonPhase { get; init; } = true;
    public bool ShowSolarTerm { get; init; } = true;

    public WidgetBackgroundStyle BackgroundStyle { get; init; } = WidgetBackgroundStyle.Glass;
    /// <summary>Widget glass opacity, percent (40..100).</summary>
    public int WidgetOpacityPercent { get; init; } = 100;

    public GregorianDateFormat GregorianFormat { get; init; } = GregorianDateFormat.DayMonth;
    public LunarDateFormat LunarFormat { get; init; } = LunarDateFormat.MonthName;
}
