using LunarHome.Core.Enums;
using LunarHome.Core.Interfaces;
using LunarHome.Core.Models;
using static LunarHome.Core.Services.Astronomy.AstronomicalFormulas;

namespace LunarHome.Core.Services;

/// <summary>
/// Moon phase from the ecliptic elongation (Moon longitude − Sun longitude).
/// Principal phases are the instants where elongation = 0°, 90°, 180°, 270°.
/// Accuracy is about ±1 hour for principal phase times (truncated series), which is ample for a calendar.
/// </summary>
public sealed class MoonPhaseService : IMoonPhaseService
{
    private static readonly TimeSpan VietnamOffset = TimeSpan.FromHours(SolarLunarConverter.VietnamTimeZone);
    private const double MeanDailyMotion = 12.19; // degrees/day, mean elongation rate
    /// <summary>Within this many degrees of a principal angle the instantaneous phase is reported as the principal phase.</summary>
    private const double PrincipalToleranceDegrees = 6.0;

    public MoonPhaseInfo GetPhaseAt(DateTimeOffset instant)
    {
        double e = ElongationDegrees(UnixToJulianDay(instant));
        return new MoonPhaseInfo(ClassifyInstant(e), e, Illumination(e), null);
    }

    public MoonPhaseInfo GetPhaseForDay(DateOnly solar)
    {
        var start = new DateTimeOffset(solar.Year, solar.Month, solar.Day, 0, 0, 0, VietnamOffset);
        double jd0 = UnixToJulianDay(start);
        double jd1 = jd0 + 1.0;
        double e0 = ElongationDegrees(jd0);
        double e1 = ElongationDegrees(jd1);
        int q0 = (int)Math.Floor(e0 / 90.0) % 4;
        int q1 = (int)Math.Floor(e1 / 90.0) % 4;
        if (q0 != q1)
        {
            double target = q1 * 90.0;
            double jd = SolveElongation(jd0, jd1, target);
            var kind = q1 switch
            {
                0 => MoonPhaseKind.NewMoon,
                1 => MoonPhaseKind.FirstQuarter,
                2 => MoonPhaseKind.FullMoon,
                _ => MoonPhaseKind.LastQuarter,
            };
            return new MoonPhaseInfo(kind, target, Illumination(target), JulianDayToUnix(jd).ToOffset(VietnamOffset));
        }

        double eNoon = ElongationDegrees(jd0 + 0.5);
        var k = (int)Math.Floor(eNoon / 90.0) switch
        {
            0 => MoonPhaseKind.WaxingCrescent,
            1 => MoonPhaseKind.WaxingGibbous,
            2 => MoonPhaseKind.WaningGibbous,
            _ => MoonPhaseKind.WaningCrescent,
        };
        return new MoonPhaseInfo(k, eNoon, Illumination(eNoon), null);
    }

    public (MoonPhaseKind Kind, DateTimeOffset Time) GetNextPrincipalPhase(DateTimeOffset after)
    {
        double jd = UnixToJulianDay(after);
        double e = ElongationDegrees(jd);
        int nextQuarter = ((int)Math.Floor(e / 90.0) + 1) % 4;
        double target = nextQuarter * 90.0;
        double t = jd + Wrap180(target - e + 360.0) / MeanDailyMotion;
        // Newton-style refinement with the mean motion; converges in a few iterations.
        for (int i = 0; i < 30; i++)
        {
            double diff = Wrap180(target - ElongationDegrees(t));
            if (Math.Abs(diff) < 1e-5) break;
            t += diff / MeanDailyMotion;
        }
        var kind = nextQuarter switch
        {
            0 => MoonPhaseKind.NewMoon,
            1 => MoonPhaseKind.FirstQuarter,
            2 => MoonPhaseKind.FullMoon,
            _ => MoonPhaseKind.LastQuarter,
        };
        return (kind, JulianDayToUnix(t).ToOffset(VietnamOffset));
    }

    // ------------------------------------------------------------ helpers

    private static double Illumination(double elongationDeg) => (1 - Math.Cos(elongationDeg * Math.PI / 180.0)) / 2.0;

    private static MoonPhaseKind ClassifyInstant(double e)
    {
        if (e < PrincipalToleranceDegrees || e >= 360 - PrincipalToleranceDegrees) return MoonPhaseKind.NewMoon;
        if (Math.Abs(e - 90) < PrincipalToleranceDegrees) return MoonPhaseKind.FirstQuarter;
        if (Math.Abs(e - 180) < PrincipalToleranceDegrees) return MoonPhaseKind.FullMoon;
        if (Math.Abs(e - 270) < PrincipalToleranceDegrees) return MoonPhaseKind.LastQuarter;
        return (int)Math.Floor(e / 90.0) switch
        {
            0 => MoonPhaseKind.WaxingCrescent,
            1 => MoonPhaseKind.WaxingGibbous,
            2 => MoonPhaseKind.WaningGibbous,
            _ => MoonPhaseKind.WaningCrescent,
        };
    }

    /// <summary>Wrap an angle difference to [-180, 180).</summary>
    private static double Wrap180(double d) => ((d % 360.0) + 540.0) % 360.0 - 180.0;

    /// <summary>Bisection: time in [jdLo, jdHi] where elongation passes <paramref name="targetDeg"/>.</summary>
    private static double SolveElongation(double jdLo, double jdHi, double targetDeg)
    {
        for (int i = 0; i < 40; i++)
        {
            double mid = (jdLo + jdHi) / 2;
            if (Wrap180(ElongationDegrees(mid) - targetDeg) < 0) jdLo = mid; else jdHi = mid;
        }
        return (jdLo + jdHi) / 2;
    }
}
