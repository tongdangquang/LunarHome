using LunarHome.Core.Models;

namespace LunarHome.Core.Interfaces;

public interface ISolarLunarConverter
{
    /// <summary>Gregorian to Vietnamese lunar date (UTC+7).</summary>
    LunarDate ToLunar(DateOnly solar);

    /// <summary>Vietnamese lunar date to Gregorian; null when the lunar date does not exist.</summary>
    DateOnly? ToSolar(LunarDate lunar);

    /// <summary>The solar term whose start (Sun crossing a multiple of 15°) falls on this day (UTC+7), or null.</summary>
    SolarTerm? GetSolarTermStartingOn(DateOnly solar);
}

public interface ICanChiCalculator
{
    CanChi GetDay(DateOnly solar);
    /// <summary>Month Can-Chi using the lunar month number (leap months share the name of the month they follow).</summary>
    CanChi GetMonth(LunarDate lunar);
    CanChi GetYear(int lunarYear);
    /// <summary>The 12 hour-slots of a day, with Can-Chi derived from the day's Can.</summary>
    IReadOnlyList<CanChi> GetHours(DateOnly solar);
}

public interface IMoonPhaseService
{
    /// <summary>Moon state at an instant.</summary>
    MoonPhaseInfo GetPhaseAt(DateTimeOffset instant);

    /// <summary>
    /// Moon state for a calendar day (UTC+7). If a principal phase (new, quarters, full)
    /// occurs during that day, it is reported as the day's phase.
    /// </summary>
    MoonPhaseInfo GetPhaseForDay(DateOnly solar);

    /// <summary>First principal phase strictly after the instant.</summary>
    (Enums.MoonPhaseKind Kind, DateTimeOffset Time) GetNextPrincipalPhase(DateTimeOffset after);
}

public interface IHolidayProvider
{
    IReadOnlyList<CalendarEvent> GetEvents(DateOnly solar, LunarDate lunar, ISolarLunarConverter converter);
}

public interface ILunarCalendarService
{
    DayInfo GetDayInfo(DateOnly solar);
    /// <summary>All days of a Gregorian month.</summary>
    IReadOnlyList<DayInfo> GetMonth(int year, int month);
    DateOnly? LunarToSolar(LunarDate lunar);
}

/// <summary>Persistent key/value storage (Android SharedPreferences in the app).</summary>
public interface ISettingsStore
{
    string? Get(string key);
    void Set(string key, string value);
}

public interface ISettingsService
{
    AppSettings Current { get; }
    void Save(AppSettings settings);
    event EventHandler<AppSettings>? Changed;
}
