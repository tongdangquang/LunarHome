using LunarHome.Core.Enums;

namespace LunarHome.Core.Models;

/// <summary>A Vietnamese lunar date.</summary>
public readonly record struct LunarDate(int Day, int Month, int Year, bool IsLeapMonth)
{
    public bool IsFirstDay => Day == 1;
    public bool IsFullMoonDay => Day == 15;
    public override string ToString() => $"{Day:00}/{Month:00}{(IsLeapMonth ? " (nhuận)" : "")}/{Year}";
}

/// <summary>A Can-Chi (sexagenary) pair. Indices: Can 0..9 (Giáp..Quý), Chi 0..11 (Tý..Hợi).</summary>
public readonly record struct CanChi(int CanIndex, int ChiIndex)
{
    public static readonly string[] Can = { "Giáp", "Ất", "Bính", "Đinh", "Mậu", "Kỷ", "Canh", "Tân", "Nhâm", "Quý" };
    public static readonly string[] Chi = { "Tý", "Sửu", "Dần", "Mão", "Thìn", "Tỵ", "Ngọ", "Mùi", "Thân", "Dậu", "Tuất", "Hợi" };

    public string CanName => Can[CanIndex];
    public string ChiName => Chi[ChiIndex];
    public override string ToString() => $"{CanName} {ChiName}";
}

/// <summary>One of the 24 solar terms (Tiết khí).</summary>
public sealed record SolarTerm(int Index, string Name, int LongitudeDegrees);

/// <summary>An hour-slot (một trong 12 canh giờ) of a day.</summary>
public sealed record AuspiciousHour(CanChi CanChi, string TimeRange)
{
    public override string ToString() => $"{CanChi.ChiName} ({TimeRange})";
}

public sealed record CalendarEvent(string Name, CalendarEventKind Kind);

/// <summary>Moon state at a moment or for a calendar day.</summary>
public sealed record MoonPhaseInfo(
    MoonPhaseKind Kind,
    double ElongationDegrees,
    double Illumination,
    DateTimeOffset? PrincipalPhaseTime)
{
    public string Name => Kind switch
    {
        MoonPhaseKind.NewMoon => "Trăng mới",
        MoonPhaseKind.WaxingCrescent => "Trăng lưỡi liềm đầu tháng",
        MoonPhaseKind.FirstQuarter => "Trăng bán nguyệt đầu tháng",
        MoonPhaseKind.WaxingGibbous => "Trăng khuyết đầu tháng",
        MoonPhaseKind.FullMoon => "Trăng tròn",
        MoonPhaseKind.WaningGibbous => "Trăng khuyết cuối tháng",
        MoonPhaseKind.LastQuarter => "Trăng bán nguyệt cuối tháng",
        _ => "Trăng lưỡi liềm cuối tháng",
    };
}

/// <summary>
/// Everything known about one Gregorian day. Fields are split into
/// mathematically <b>calculated</b> data and <b>traditional interpretation</b>.
/// </summary>
public sealed record DayInfo
{
    // ---- Calculated (astronomical / arithmetic) ----
    public required DateOnly Solar { get; init; }
    public required DayOfWeek Weekday { get; init; }
    public required LunarDate Lunar { get; init; }
    public required CanChi DayCanChi { get; init; }
    public required CanChi MonthCanChi { get; init; }
    public required CanChi YearCanChi { get; init; }
    /// <summary>The solar term that begins on this day, if any.</summary>
    public SolarTerm? SolarTerm { get; init; }
    public required MoonPhaseInfo Moon { get; init; }

    // ---- Traditional interpretation (rule tables, not astronomy) ----
    public required IReadOnlyList<AuspiciousHour> AuspiciousHours { get; init; }
    public required IReadOnlyList<CalendarEvent> Events { get; init; }

    public bool IsPublicHoliday => Events.Any(e => e.Kind == CalendarEventKind.PublicHoliday);
}
