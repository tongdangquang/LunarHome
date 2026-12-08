using System.Collections.Concurrent;
using LunarHome.Core.Interfaces;
using LunarHome.Core.Models;
using static LunarHome.Core.Services.Astronomy.AstronomicalFormulas;

namespace LunarHome.Core.Services;

/// <summary>
/// Gregorian ⇄ Vietnamese lunar calendar conversion.
///
/// Rules of the Vietnamese lunisolar calendar (same as the Chinese one, but evaluated at UTC+7,
/// which is why a few years differ from the Chinese calendar):
///  1. A lunar month starts on the local day containing the astronomical new moon.
///  2. Lunar month 11 is the month containing the winter solstice (Sun longitude 270°).
///  3. In a year with 13 new moons between two consecutive month-11s, the first month that
///     contains no major solar term (trung khí, Sun longitude multiple of 30°) is the leap month.
///
/// Algorithm: Hồ Ngọc Đức, "Âm lịch Việt Nam" (https://www.informatik.uni-leipzig.de/~duc/amlich/),
/// based on Jean Meeus, "Astronomical Algorithms". Free for non-commercial use with attribution.
/// This C# code is an independent re-implementation of the published algorithm.
/// </summary>
public sealed class SolarLunarConverter : ISolarLunarConverter
{
    public const double VietnamTimeZone = 7.0;
    private const double EpochJd = 2415021.076998695; // JD of new moon k = 0 (1900-01-01)

    private static readonly string[] SolarTermNames =
    {
        "Xuân phân", "Thanh minh", "Cốc vũ", "Lập hạ", "Tiểu mãn", "Mang chủng",
        "Hạ chí", "Tiểu thử", "Đại thử", "Lập thu", "Xử thử", "Bạch lộ",
        "Thu phân", "Hàn lộ", "Sương giáng", "Lập đông", "Tiểu tuyết", "Đại tuyết",
        "Đông chí", "Tiểu hàn", "Đại hàn", "Lập xuân", "Vũ thủy", "Kinh trập",
    };

    private readonly double _tz;
    private readonly ConcurrentDictionary<int, int> _month11Cache = new();
    private readonly ConcurrentDictionary<int, int> _leapOffsetCache = new();

    public SolarLunarConverter(double timeZoneHours = VietnamTimeZone) => _tz = timeZoneHours;

    // ---------------------------------------------------------------- public API

    public LunarDate ToLunar(DateOnly solar)
    {
        int dayNumber = JulianDayFromDate(solar.Day, solar.Month, solar.Year);
        int k = (int)Math.Floor((dayNumber - EpochJd) / SynodicMonth);
        // The estimate of k can be off by one near month boundaries (the original published algorithm
        // can return day 0 for a few dates, e.g. 2054-07-05); correct it until
        // NewMoonDay(k) <= dayNumber < NewMoonDay(k + 1).
        while (NewMoonDay(k + 1) <= dayNumber) k++;
        while (NewMoonDay(k) > dayNumber) k--;
        int monthStart = NewMoonDay(k);

        int a11 = LunarMonth11(solar.Year);
        int b11 = a11;
        int lunarYear;
        if (a11 >= monthStart)
        {
            lunarYear = solar.Year;
            a11 = LunarMonth11(solar.Year - 1);
        }
        else
        {
            lunarYear = solar.Year + 1;
            b11 = LunarMonth11(solar.Year + 1);
        }

        int lunarDay = dayNumber - monthStart + 1;
        int diff = (monthStart - a11) / 29;
        bool leap = false;
        int lunarMonth = diff + 11;
        if (b11 - a11 > 365)
        {
            int leapMonthDiff = LeapMonthOffset(a11);
            if (diff >= leapMonthDiff)
            {
                lunarMonth = diff + 10;
                if (diff == leapMonthDiff) leap = true;
            }
        }
        if (lunarMonth > 12) lunarMonth -= 12;
        if (lunarMonth >= 11 && diff < 4) lunarYear -= 1;
        return new LunarDate(lunarDay, lunarMonth, lunarYear, leap);
    }

    public DateOnly? ToSolar(LunarDate lunar)
    {
        if (lunar.Day < 1 || lunar.Day > 30 || lunar.Month < 1 || lunar.Month > 12) return null;

        int a11, b11;
        if (lunar.Month < 11)
        {
            a11 = LunarMonth11(lunar.Year - 1);
            b11 = LunarMonth11(lunar.Year);
        }
        else
        {
            a11 = LunarMonth11(lunar.Year);
            b11 = LunarMonth11(lunar.Year + 1);
        }

        int k = (int)Math.Floor(0.5 + (a11 - EpochJd) / SynodicMonth);
        int off = lunar.Month - 11;
        if (off < 0) off += 12;
        if (b11 - a11 > 365)
        {
            int leapOff = LeapMonthOffset(a11);
            int leapMonth = leapOff - 2;
            if (leapMonth < 0) leapMonth += 12;
            if (lunar.IsLeapMonth && lunar.Month != leapMonth) return null;
            if (lunar.IsLeapMonth || off >= leapOff) off += 1;
        }
        else if (lunar.IsLeapMonth)
        {
            return null;
        }

        int monthStart = NewMoonDay(k + off);
        int nextStart = NewMoonDay(k + off + 1);
        if (lunar.Day > nextStart - monthStart) return null; // e.g. day 30 of a 29-day month

        var (d, m, y) = DateFromJulianDay(monthStart + lunar.Day - 1);
        return new DateOnly(y, m, d);
    }

    public SolarTerm? GetSolarTermStartingOn(DateOnly solar)
    {
        int jd = JulianDayFromDate(solar.Day, solar.Month, solar.Year);
        int before = SunTermIndex(jd);
        int after = SunTermIndex(jd + 1);
        if (before == after) return null;
        // Index = floor(longitude / 15°); after-crossing index is the term that begins today.
        int termIdx = after;
        return new SolarTerm(termIdx, SolarTermNames[termIdx], termIdx * 15);
    }

    // ---------------------------------------------------------------- algorithm internals

    /// <summary>Local day number (JDN) on which the k-th new moon occurs.</summary>
    private int NewMoonDay(int k) => (int)Math.Floor(NewMoon(k) + 0.5 + _tz / 24.0);

    /// <summary>Sun longitude sector (0..11, each 30°) at local midnight starting JDN <paramref name="dayNumber"/>.</summary>
    private int SunLongitudeSector(int dayNumber)
        => (int)Math.Floor(SunLongitude(dayNumber - 0.5 - _tz / 24.0) / Math.PI * 6);

    /// <summary>Sun longitude 15° sector (0..23) at the start of local day JDN.</summary>
    private int SunTermIndex(int dayNumber)
        => (int)Math.Floor(SunLongitude(dayNumber - 0.5 - _tz / 24.0) / Math.PI * 12);

    /// <summary>JDN of the start of lunar month 11 (the one containing the winter solstice) of the given Gregorian year.</summary>
    private int LunarMonth11(int year) => _month11Cache.GetOrAdd(year, yy =>
    {
        int off = JulianDayFromDate(31, 12, yy) - 2415021;
        int k = (int)Math.Floor(off / SynodicMonth);
        int nm = NewMoonDay(k);
        // If the Sun is already at/after 270° (sector ≥ 9) at that new moon, month 11 started a month earlier.
        if (SunLongitudeSector(nm) >= 9) nm = NewMoonDay(k - 1);
        return nm;
    });

    /// <summary>Offset (in months after month 11 a11) of the leap month in a 13-month year.</summary>
    private int LeapMonthOffset(int a11) => _leapOffsetCache.GetOrAdd(a11, start =>
    {
        int k = (int)Math.Floor((start - EpochJd) / SynodicMonth + 0.5);
        int i = 1; // start with the month following lunar month 11
        int arc = SunLongitudeSector(NewMoonDay(k + i));
        int last;
        do
        {
            last = arc;
            i++;
            arc = SunLongitudeSector(NewMoonDay(k + i));
        } while (arc != last && i < 14);
        return i - 1;
    });
}
