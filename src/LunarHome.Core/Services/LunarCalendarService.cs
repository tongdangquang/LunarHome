using LunarHome.Core.Interfaces;
using LunarHome.Core.Models;

namespace LunarHome.Core.Services;

/// <summary>
/// Composes all calendar services into <see cref="DayInfo"/>.
/// </summary>
public sealed class LunarCalendarService : ILunarCalendarService
{
    private readonly ISolarLunarConverter _converter;
    private readonly ICanChiCalculator _canChi;
    private readonly IMoonPhaseService _moon;
    private readonly IHolidayProvider _holidays;

    public LunarCalendarService(
        ISolarLunarConverter converter,
        ICanChiCalculator canChi,
        IMoonPhaseService moon,
        IHolidayProvider holidays)
    {
        _converter = converter;
        _canChi = canChi;
        _moon = moon;
        _holidays = holidays;
    }

    public DayInfo GetDayInfo(DateOnly solar)
    {
        var lunar = _converter.ToLunar(solar);
        var dayCanChi = _canChi.GetDay(solar);
        return new DayInfo
        {
            Solar = solar,
            Weekday = solar.DayOfWeek,
            Lunar = lunar,
            DayCanChi = dayCanChi,
            MonthCanChi = _canChi.GetMonth(lunar),
            YearCanChi = _canChi.GetYear(lunar.Year),
            SolarTerm = _converter.GetSolarTermStartingOn(solar),
            Moon = _moon.GetPhaseForDay(solar),
            AuspiciousHours = AuspiciousHourTable.GetFor(dayCanChi.ChiIndex, _canChi.GetHours(solar)),
            Events = _holidays.GetEvents(solar, lunar, _converter),
        };
    }

    public IReadOnlyList<DayInfo> GetMonth(int year, int month)
    {
        int days = DateTime.DaysInMonth(year, month);
        var result = new DayInfo[days];
        for (int d = 1; d <= days; d++) result[d - 1] = GetDayInfo(new DateOnly(year, month, d));
        return result;
    }

    public DateOnly? LunarToSolar(LunarDate lunar) => _converter.ToSolar(lunar);
}

/// <summary>
/// Giờ hoàng đạo (six auspicious hours) — a TRADITIONAL rule table, not an astronomical result.
/// Each pair of day-Chi shares the same set of hours (Lục Hợp / "Thanh Long, Minh Đường, Kim Quỹ,
/// Kim Đường, Ngọc Đường, Tư Mệnh" rotation).
/// </summary>
internal static class AuspiciousHourTable
{
    // Chi indices: Tý0 Sửu1 Dần2 Mão3 Thìn4 Tỵ5 Ngọ6 Mùi7 Thân8 Dậu9 Tuất10 Hợi11
    private static readonly int[][] ByDayChiPair =
    {
        new[] { 0, 1, 3, 6, 8, 9 },    // Tý, Ngọ
        new[] { 2, 3, 5, 8, 10, 11 },  // Sửu, Mùi
        new[] { 0, 1, 4, 5, 7, 10 },   // Dần, Thân
        new[] { 0, 2, 3, 6, 7, 9 },    // Mão, Dậu
        new[] { 2, 4, 5, 8, 9, 11 },   // Thìn, Tuất
        new[] { 1, 4, 6, 7, 10, 11 },  // Tỵ, Hợi
    };

    private static readonly string[] Ranges =
    {
        "23h-1h", "1h-3h", "3h-5h", "5h-7h", "7h-9h", "9h-11h",
        "11h-13h", "13h-15h", "15h-17h", "17h-19h", "19h-21h", "21h-23h",
    };

    public static IReadOnlyList<AuspiciousHour> GetFor(int dayChiIndex, IReadOnlyList<CanChi> hours)
        => ByDayChiPair[dayChiIndex % 6]
            .Select(i => new AuspiciousHour(hours[i], Ranges[i]))
            .ToArray();
}
