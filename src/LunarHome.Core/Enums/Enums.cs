namespace LunarHome.Core.Enums;

/// <summary>Eight conventional moon phases.</summary>
public enum MoonPhaseKind
{
    NewMoon = 0,
    WaxingCrescent = 1,
    FirstQuarter = 2,
    WaxingGibbous = 3,
    FullMoon = 4,
    WaningGibbous = 5,
    LastQuarter = 6,
    WaningCrescent = 7,
}

public enum WidgetBackgroundStyle
{
    Aurora = 0,
    Midnight = 1,
    Emerald = 2,
    Lavender = 3, Glass = 4,
}

public enum GregorianDateFormat
{
    /// <summary>08/12/2026</summary>
    Numeric = 0,
    /// <summary>8 tháng 12</summary>
    DayMonth = 1,
    /// <summary>8 tháng 12, 2026</summary>
    Long = 2,
}

public enum LunarDateFormat
{
    /// <summary>29/10</summary>
    Numeric = 0,
    /// <summary>Tháng Mười</summary>
    MonthName = 1,
}

public enum CalendarEventKind
{
    /// <summary>Official Vietnamese public holiday.</summary>
    PublicHoliday = 0,
    /// <summary>Traditional (lunar) festival or observance.</summary>
    Traditional = 1,
    /// <summary>Gregorian commemorative day, not a day off.</summary>
    Commemoration = 2,
}
