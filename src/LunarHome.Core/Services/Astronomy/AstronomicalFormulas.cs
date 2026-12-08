namespace LunarHome.Core.Services.Astronomy;

/// <summary>
/// Astronomical formulas.
///
/// Sources
///  - Julian-day conversion, mean/true new moon and Sun longitude as used by Hồ Ngọc Đức's
///    "Âm lịch Việt Nam" algorithm (https://www.informatik.uni-leipzig.de/~duc/amlich/),
///    which is itself based on Jean Meeus, "Astronomical Algorithms" (Willmann-Bell, 1991), ch. 25, 47, 49.
///    The algorithm is published for free (non-commercial) use with attribution; this
///    implementation is an independent C# re-write for personal use.
///  - Moon longitude: truncated Meeus ch. 47 series (13 largest periodic terms, ≈0.1° accuracy).
/// </summary>
internal static class AstronomicalFormulas
{
    public const double SynodicMonth = 29.530588853;
    private const double Dr = Math.PI / 180.0;

    /// <summary>Julian Day Number (integer, noon-based) of a Gregorian calendar date.</summary>
    public static int JulianDayFromDate(int day, int month, int year)
    {
        int a = (14 - month) / 12;
        int y = year + 4800 - a;
        int m = month + 12 * a - 3;
        int jd = day + (153 * m + 2) / 5 + 365 * y + y / 4 - y / 100 + y / 400 - 32045;
        if (jd < 2299161)
            jd = day + (153 * m + 2) / 5 + 365 * y + y / 4 - 32083;
        return jd;
    }

    public static (int Day, int Month, int Year) DateFromJulianDay(int jd)
    {
        int b, c;
        if (jd > 2299160)
        {
            int a = jd + 32044;
            b = (4 * a + 3) / 146097;
            c = a - b * 146097 / 4;
        }
        else
        {
            b = 0;
            c = jd + 32082;
        }
        int d = (4 * c + 3) / 1461;
        int e = c - 1461 * d / 4;
        int m = (5 * e + 2) / 153;
        int day = e - (153 * m + 2) / 5 + 1;
        int month = m + 3 - 12 * (m / 10);
        int year = b * 100 + d - 4800 + m / 10;
        return (day, month, year);
    }

    /// <summary>Julian Day (fractional, UT) of the k-th new moon since 1900-01-01 (Meeus ch. 49).</summary>
    public static double NewMoon(int k)
    {
        double T = k / 1236.85;
        double T2 = T * T, T3 = T2 * T;
        double jd1 = 2415020.75933 + SynodicMonth * k + 0.0001178 * T2 - 0.000000155 * T3;
        jd1 += 0.00033 * Math.Sin((166.56 + 132.87 * T - 0.009173 * T2) * Dr);
        double M = 359.2242 + 29.10535608 * k - 0.0000333 * T2 - 0.00000347 * T3;
        double Mpr = 306.0253 + 385.81691806 * k + 0.0107306 * T2 + 0.00001236 * T3;
        double F = 21.2964 + 390.67050646 * k - 0.0016528 * T2 - 0.00000239 * T3;
        double c1 = (0.1734 - 0.000393 * T) * Math.Sin(M * Dr) + 0.0021 * Math.Sin(2 * Dr * M);
        c1 -= 0.4068 * Math.Sin(Mpr * Dr) - 0.0161 * Math.Sin(Dr * 2 * Mpr);
        c1 -= 0.0004 * Math.Sin(Dr * 3 * Mpr);
        c1 += 0.0104 * Math.Sin(Dr * 2 * F) - 0.0051 * Math.Sin(Dr * (M + Mpr));
        c1 -= 0.0074 * Math.Sin(Dr * (M - Mpr)) - 0.0004 * Math.Sin(Dr * (2 * F + M));
        c1 -= 0.0004 * Math.Sin(Dr * (2 * F - M)) + 0.0006 * Math.Sin(Dr * (2 * F + Mpr));
        c1 += 0.0010 * Math.Sin(Dr * (2 * F - Mpr)) + 0.0005 * Math.Sin(Dr * (2 * Mpr + M));
        double deltaT = T < -11
            ? 0.001 + 0.000839 * T + 0.0002261 * T2 - 0.00000845 * T3 - 0.000000081 * T * T3
            : -0.000278 + 0.000265 * T + 0.000262 * T2;
        return jd1 + c1 - deltaT;
    }

    /// <summary>Sun's apparent ecliptic longitude in radians [0, 2π) at a Julian Day (UT).</summary>
    public static double SunLongitude(double jd)
    {
        double T = (jd - 2451545.0) / 36525.0;
        double T2 = T * T;
        double M = 357.52910 + 35999.05030 * T - 0.0001559 * T2 - 0.00000048 * T * T2;
        double L0 = 280.46645 + 36000.76983 * T + 0.0003032 * T2;
        double dl = (1.914600 - 0.004817 * T - 0.000014 * T2) * Math.Sin(Dr * M);
        dl += (0.019993 - 0.000101 * T) * Math.Sin(Dr * 2 * M) + 0.000290 * Math.Sin(Dr * 3 * M);
        double L = (L0 + dl) * Dr;
        return L - Math.PI * 2 * Math.Floor(L / (Math.PI * 2));
    }

    /// <summary>Moon's geocentric ecliptic longitude in degrees [0, 360) (truncated Meeus ch. 47).</summary>
    public static double MoonLongitudeDegrees(double jd)
    {
        double T = (jd - 2451545.0) / 36525.0;
        double Lp = 218.3164477 + 481267.88123421 * T;
        double D = (297.8501921 + 445267.1114034 * T) * Dr;
        double M = (357.5291092 + 35999.0502909 * T) * Dr;
        double Mp = (134.9633964 + 477198.8675055 * T) * Dr;
        double F = (93.2720950 + 483202.0175233 * T) * Dr;
        double sum =
            6.288774 * Math.Sin(Mp)
          + 1.274027 * Math.Sin(2 * D - Mp)
          + 0.658314 * Math.Sin(2 * D)
          + 0.213618 * Math.Sin(2 * Mp)
          - 0.185116 * Math.Sin(M)
          - 0.114332 * Math.Sin(2 * F)
          + 0.058793 * Math.Sin(2 * D - 2 * Mp)
          + 0.057066 * Math.Sin(2 * D - M - Mp)
          + 0.053322 * Math.Sin(2 * D + Mp)
          + 0.045758 * Math.Sin(2 * D - M)
          - 0.040923 * Math.Sin(M - Mp)
          - 0.034720 * Math.Sin(D)
          - 0.030383 * Math.Sin(M + Mp);
        return Normalize360(Lp + sum);
    }

    /// <summary>Moon-minus-Sun ecliptic longitude in degrees [0, 360): 0 = new, 90 = first quarter, 180 = full, 270 = last quarter.</summary>
    public static double ElongationDegrees(double jd)
        => Normalize360(MoonLongitudeDegrees(jd) - SunLongitude(jd) / Dr);

    public static double Normalize360(double deg)
    {
        deg %= 360.0;
        return deg < 0 ? deg + 360.0 : deg;
    }

    public static double UnixToJulianDay(DateTimeOffset t) => t.ToUnixTimeMilliseconds() / 86400000.0 + 2440587.5;
    public static DateTimeOffset JulianDayToUnix(double jd)
        => DateTimeOffset.FromUnixTimeMilliseconds((long)Math.Round((jd - 2440587.5) * 86400000.0));
}
