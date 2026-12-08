using LunarHome.Core.Interfaces;
using LunarHome.Core.Models;
using static LunarHome.Core.Services.Astronomy.AstronomicalFormulas;

namespace LunarHome.Core.Services;

/// <summary>
/// Can-Chi (sexagenary cycle) calculation.
///  - Day: from the Julian Day Number; day 2000-01-01 is Mậu Ngọ.
///  - Month: derived from the lunar month number and year (the common Vietnamese almanac convention;
///    strict Bát Tự uses solar-term boundaries instead — noted as a known difference).
///  - Year: from the lunar year number.
/// </summary>
public sealed class CanChiCalculator : ICanChiCalculator
{
    public CanChi GetDay(DateOnly solar)
    {
        int jd = JulianDayFromDate(solar.Day, solar.Month, solar.Year);
        return new CanChi((jd + 9) % 10, (jd + 1) % 12);
    }

    public CanChi GetMonth(LunarDate lunar)
        => new(Mod(lunar.Year * 12 + lunar.Month + 3, 10), Mod(lunar.Month + 1, 12));

    public CanChi GetYear(int lunarYear)
        => new(Mod(lunarYear + 6, 10), Mod(lunarYear + 8, 12));

    public IReadOnlyList<CanChi> GetHours(DateOnly solar)
    {
        // Giờ Tý's Can follows the "Ngũ Tý độn" rule: Giáp/Kỷ day → Giáp Tý, Ất/Canh → Bính Tý, ...
        int tyCan = GetDay(solar).CanIndex % 5 * 2;
        var hours = new CanChi[12];
        for (int i = 0; i < 12; i++) hours[i] = new CanChi((tyCan + i) % 10, i);
        return hours;
    }

    private static int Mod(int v, int m) => ((v % m) + m) % m;
}
