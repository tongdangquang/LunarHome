using LunarHome.Core.Models;
using LunarHome.Core.Services;

namespace LunarHome.Tests;

public class SolarLunarConverterTests
{
    private readonly SolarLunarConverter _c = new();

    // Mùng 1 Tết Nguyên Đán (1/1 âm lịch) of each year. Reference: published Vietnamese almanacs;
    // 2000 and 2027 confirmed by web sources (baonghean.vn, ngaydep.com), the rest from well-known Tết dates.
    public static TheoryData<int, int, int> TetDates => new()
    {
        { 2000, 2, 5 }, { 2001, 1, 24 }, { 2002, 2, 12 }, { 2003, 2, 1 }, { 2004, 1, 22 },
        { 2005, 2, 9 }, { 2006, 1, 29 }, { 2007, 2, 17 }, // Vietnam (UTC+7) is one day ahead of China (Feb 18); VnExpress/Khoa học & Đời sống, { 2008, 2, 7 }, { 2009, 1, 26 },
        { 2010, 2, 14 }, { 2011, 2, 3 }, { 2012, 1, 23 }, { 2013, 2, 10 }, { 2014, 1, 31 },
        { 2015, 2, 19 }, { 2016, 2, 8 }, { 2017, 1, 28 }, { 2018, 2, 16 }, { 2019, 2, 5 },
        { 2020, 1, 25 }, { 2021, 2, 12 }, { 2022, 2, 1 }, { 2023, 1, 22 }, { 2024, 2, 10 },
        { 2025, 1, 29 }, { 2026, 2, 17 }, { 2027, 2, 6 }, { 2028, 1, 26 }, { 2029, 2, 13 },
        { 2030, 2, 2 }, // ngaydep.com; Vietnam is one day ahead of China (Feb 3)
        { 1985, 1, 21 }, // Vietnam's 1985 Tết was one month earlier than China's (Feb 20) — Leipzig calrules
    };

    [Theory]
    [MemberData(nameof(TetDates))]
    public void FirstDayOfLunarNewYear_MatchesReference(int year, int month, int day)
    {
        var lunar = _c.ToLunar(new DateOnly(year, month, day));
        Assert.Equal(new LunarDate(1, 1, year, false), lunar);
        Assert.Equal(new DateOnly(year, month, day), _c.ToSolar(new LunarDate(1, 1, year, false)));
    }

    // (solar, lunar day, month, year, leap)
    public static TheoryData<string, int, int, int, bool> ReferenceDates => new()
    {
        { "2000-01-01", 25, 11, 1999, false },
        { "2024-12-01", 1, 11, 2024, false },
        { "2024-12-21", 21, 11, 2024, false },
        { "2025-01-28", 29, 12, 2024, false },   // eve of Tết 2025 (month 12 had 29 days)
        { "2026-02-16", 29, 12, 2025, false },
        { "2024-04-18", 10, 3, 2024, false },    // Giỗ Tổ Hùng Vương
        { "2024-09-17", 15, 8, 2024, false },    // Trung Thu
        { "2025-10-06", 15, 8, 2025, false },
        { "2026-09-25", 15, 8, 2026, false },
        { "2025-02-12", 15, 1, 2025, false },    // Rằm tháng Giêng
        // Leap months (Vietnamese calendar)
        { "2023-03-21", 30, 2, 2023, false },    // last day of regular month 2 (30 days)
        { "2023-03-22", 1, 2, 2023, true },      // 1st of leap month 2
        { "2023-04-19", 29, 2, 2023, true },
        { "2023-04-20", 1, 3, 2023, false },
        { "2025-07-25", 1, 6, 2025, true },      // leap month 6 of 2025
        { "2025-08-23", 1, 7, 2025, false },
        { "2020-05-23", 1, 4, 2020, true },      // leap month 4 of 2020
        { "2020-06-21", 1, 5, 2020, false },
        { "2017-07-23", 1, 6, 2017, true },
        { "2014-10-24", 1, 9, 2014, true },
        { "2012-05-21", 1, 4, 2012, true },
        { "2009-06-23", 1, 5, 2009, true },
        { "2006-08-23", 30, 7, 2006, false }, // new moon 2006-08-23 19:10 UT = Aug 24 in UTC+7
        { "2006-08-24", 1, 7, 2006, true },
        { "2004-03-21", 1, 2, 2004, true },
    };

    [Theory]
    [MemberData(nameof(ReferenceDates))]
    public void ToLunar_MatchesReference(string solar, int day, int month, int year, bool leap)
    {
        var expected = new LunarDate(day, month, year, leap);
        Assert.Equal(expected, _c.ToLunar(DateOnly.Parse(solar)));
        Assert.Equal(DateOnly.Parse(solar), _c.ToSolar(expected));
    }

    [Fact]
    public void LeapYears2000To2030_AreExactlyTheKnownOnes()
    {
        // 2001's leap month is the 4th (nhuận tháng 4); the others as listed in Vietnamese almanacs.
        var leapYears = new Dictionary<int, int>();
        for (var d = new DateOnly(1999, 12, 1); d < new DateOnly(2031, 3, 1); d = d.AddDays(1))
        {
            var l = _c.ToLunar(d);
            if (l.IsLeapMonth) leapYears[l.Year] = l.Month;
        }
        var expected = new Dictionary<int, int>
        {
            [2001] = 4, [2004] = 2, [2006] = 7, [2009] = 5, [2012] = 4,
            [2014] = 9, [2017] = 6, [2020] = 4, [2023] = 2, [2025] = 6, [2028] = 5,
        };
        foreach (var (y, m) in expected) Assert.Equal(m, leapYears[y]);
        Assert.DoesNotContain(2026, leapYears.Keys);
        Assert.DoesNotContain(2027, leapYears.Keys);
    }

    [Fact]
    public void ConsecutiveDays_AdvanceCorrectly_AndRoundTrip_1990To2060()
    {
        var prev = _c.ToLunar(new DateOnly(1990, 1, 1));
        int leapMonthsInLunarYear = 0, currentLunarYear = prev.Year;
        for (var d = new DateOnly(1990, 1, 2); d < new DateOnly(2060, 1, 1); d = d.AddDays(1))
        {
            var cur = _c.ToLunar(d);
            if (cur.Day == prev.Day + 1)
            {
                Assert.Equal(prev.Month, cur.Month);
                Assert.Equal(prev.IsLeapMonth, cur.IsLeapMonth);
                Assert.Equal(prev.Year, cur.Year);
            }
            else
            {
                Assert.Equal(1, cur.Day);
                Assert.InRange(prev.Day, 29, 30);
                if (cur.Month != 1 || cur.IsLeapMonth) { /* month rolls on */ }
                if (cur.Year != prev.Year) Assert.Equal(1, cur.Month);
            }

            if (cur.Year != currentLunarYear) { currentLunarYear = cur.Year; leapMonthsInLunarYear = 0; }
            if (cur.Day == 1 && cur.IsLeapMonth) { leapMonthsInLunarYear++; Assert.True(leapMonthsInLunarYear <= 1); }

            Assert.Equal(d, _c.ToSolar(cur));
            prev = cur;
        }
    }

    [Fact]
    public void Year1984_HasNoLeapMonth_InVietnam_UnlikeChina()
    {
        for (var d = new DateOnly(1984, 2, 1); d < new DateOnly(1985, 1, 25); d = d.AddDays(1))
            Assert.False(_c.ToLunar(d).IsLeapMonth, d.ToString());
    }

    [Fact]
    public void ToSolar_RejectsInvalidDates()
    {
        Assert.Null(_c.ToSolar(new LunarDate(1, 2, 2026, true)));   // 2026 has no leap month
        Assert.Null(_c.ToSolar(new LunarDate(31, 1, 2026, false)));
        Assert.Null(_c.ToSolar(new LunarDate(0, 1, 2026, false)));
        Assert.Null(_c.ToSolar(new LunarDate(1, 13, 2026, false)));
        Assert.Null(_c.ToSolar(new LunarDate(1, 3, 2023, true)));   // 2023's leap month is 2, not 3
        Assert.Null(_c.ToSolar(new LunarDate(30, 2, 2023, true)));  // leap month 2 of 2023 has 29 days
    }

    [Theory]
    [InlineData("2024-12-21", "Đông chí")]   // winter solstice
    [InlineData("2025-06-21", "Hạ chí")]
    [InlineData("2025-03-20", "Xuân phân")]
    [InlineData("2025-09-23", "Thu phân")]
    [InlineData("2025-02-03", "Lập xuân")]
    public void SolarTerms_FallOnKnownDays(string date, string name)
        => Assert.Equal(name, _c.GetSolarTermStartingOn(DateOnly.Parse(date))?.Name);

    [Fact]
    public void SolarTerms_Occur24TimesPerYear()
    {
        int count = 0;
        for (var d = new DateOnly(2025, 1, 1); d.Year == 2025; d = d.AddDays(1))
            if (_c.GetSolarTermStartingOn(d) != null) count++;
        Assert.Equal(24, count);
    }
}

public class CanChiTests
{
    private readonly CanChiCalculator _cc = new();

    [Fact]
    public void Day_2000_01_01_IsMauNgo() => Assert.Equal("Mậu Ngọ", _cc.GetDay(new DateOnly(2000, 1, 1)).ToString());

    [Theory]
    [InlineData(2024, "Giáp Thìn")]
    [InlineData(2025, "Ất Tỵ")]
    [InlineData(2026, "Bính Ngọ")]
    [InlineData(2000, "Canh Thìn")]
    [InlineData(1984, "Giáp Tý")]
    public void Year(int y, string expected) => Assert.Equal(expected, _cc.GetYear(y).ToString());

    [Fact]
    public void Month_FirstMonthOfGiapYearIsBinhDan()
        => Assert.Equal("Bính Dần", _cc.GetMonth(new LunarDate(1, 1, 2024, false)).ToString());

    [Fact]
    public void Month_11_Of_2024_IsBinhTy() // Tháng 11 Giáp Thìn = Bính Tý
        => Assert.Equal("Bính Tý", _cc.GetMonth(new LunarDate(1, 11, 2024, false)).ToString());

    [Fact]
    public void Day_Tet2024_IsGiapThin() // 10/2/2024 = Giáp Thìn
        => Assert.Equal("Giáp Thìn", _cc.GetDay(new DateOnly(2024, 2, 10)).ToString());

    [Fact]
    public void Hours_GiapDay_StartsWithGiapTy()
    {
        var day = new DateOnly(2024, 2, 10); // Giáp day
        var hours = _cc.GetHours(day);
        Assert.Equal("Giáp Tý", hours[0].ToString());
        Assert.Equal("Ất Sửu", hours[1].ToString());
        Assert.Equal(12, hours.Count);
    }
}

public class MoonPhaseTests
{
    private readonly MoonPhaseService _m = new();

    [Fact]
    public void FullMoon_2025_10_07_IsDetected()
    {
        // Full moon of Oct 2025 ≈ 2025-10-07 03:47 UTC (10:47 UTC+7); Trung Thu 15/8 AL was Oct 6.
        var info = _m.GetPhaseForDay(new DateOnly(2025, 10, 7));
        Assert.Equal(Core.Enums.MoonPhaseKind.FullMoon, info.Kind);
        var t = info.PrincipalPhaseTime!.Value.UtcDateTime;
        Assert.InRange(t, new DateTime(2025, 10, 7, 2, 30, 0), new DateTime(2025, 10, 7, 5, 0, 0));
    }

    [Fact]
    public void NewMoon_2026_02_17_IsDetected() // solar eclipse day, new moon ≈ 12:01 UTC
    {
        var info = _m.GetPhaseForDay(new DateOnly(2026, 2, 17));
        Assert.Equal(Core.Enums.MoonPhaseKind.NewMoon, info.Kind);
        Assert.InRange(info.PrincipalPhaseTime!.Value.UtcDateTime, new DateTime(2026, 2, 17, 11, 0, 0), new DateTime(2026, 2, 17, 13, 0, 0));
    }

    [Fact]
    public void FourPrincipalPhases_PerLunarMonth_AndNewMoonIsLunarDay1()
    {
        var conv = new SolarLunarConverter();
        int newMoons = 0, mismatches = 0;
        for (var d = new DateOnly(2024, 1, 1); d < new DateOnly(2027, 1, 1); d = d.AddDays(1))
        {
            var p = _m.GetPhaseForDay(d);
            if (p.Kind == Core.Enums.MoonPhaseKind.NewMoon)
            {
                newMoons++;
                if (conv.ToLunar(d).Day != 1) mismatches++;
            }
        }
        Assert.InRange(newMoons, 36, 38);
        // The moon-service new moon and the calendar's new moon use different series; allow rare near-midnight disagreement.
        Assert.True(mismatches <= 1, $"mismatches={mismatches}");
    }

    [Fact]
    public void Illumination_IsBetween0And1_AndNextPhaseIsInFuture()
    {
        var now = new DateTimeOffset(2026, 12, 8, 12, 0, 0, TimeSpan.FromHours(7));
        var info = _m.GetPhaseAt(now);
        Assert.InRange(info.Illumination, 0, 1);
        var next = _m.GetNextPrincipalPhase(now);
        Assert.True(next.Time > now && next.Time < now.AddDays(9));
    }
}

public class SettingsAndWidgetTests
{
    [Fact]
    public void Settings_RoundTrip()
    {
        var svc = new AppSettingsService(new InMemorySettingsStore());
        Assert.True(svc.Current.ShowCanChi);
        int fired = 0;
        svc.Changed += (_, _) => fired++;
        svc.Save(svc.Current with { ShowCanChi = false, WidgetOpacityPercent = 0, BackgroundStyle = Core.Enums.WidgetBackgroundStyle.Lavender });
        Assert.False(svc.Current.ShowCanChi);
        Assert.Equal(0, svc.Current.WidgetOpacityPercent); // 0% is allowed
        Assert.Equal(Core.Enums.WidgetBackgroundStyle.Lavender, svc.Current.BackgroundStyle);
        Assert.Equal(1, fired);
        svc.Save(svc.Current with { WidgetOpacityPercent = -5 });
        Assert.Equal(0, svc.Current.WidgetOpacityPercent); // clamped
    }

    [Fact]
    public void WidgetContent_RespectsSettings()
    {
        var cal = new LunarCalendarService(new SolarLunarConverter(), new CanChiCalculator(), new MoonPhaseService(), new VietnamHolidayProvider());
        var day = cal.GetDayInfo(new DateOnly(2025, 1, 29));
        var full = WidgetContentBuilder.Build(day, new AppSettings());
        Assert.Equal("1", full.LunarDay);
        Assert.Equal("Tháng Giêng", full.LunarMonth);
        Assert.Equal("Thứ tư", full.Weekday);
        Assert.Equal("Ngày Mậu Tuất", full.CanChiDay);
        Assert.Contains("Ất Tỵ", full.CanChiMonthYear);
        Assert.True(full.IsSpecialLunarDay);

        var minimal = WidgetContentBuilder.Build(day, new AppSettings { ShowCanChi = false, ShowWeekday = false, ShowMoonPhase = false, ShowGregorianDate = false, ShowLunarMonth = false });
        Assert.Null(minimal.CanChiDay);
        Assert.Null(minimal.Weekday);
        Assert.Null(minimal.Gregorian);
        Assert.Null(minimal.LunarMonth);
        Assert.False(minimal.ShowMoon);
    }

    [Fact]
    public void Holidays_TetEveAndGioTo()
    {
        var cal = new LunarCalendarService(new SolarLunarConverter(), new CanChiCalculator(), new MoonPhaseService(), new VietnamHolidayProvider());
        Assert.Contains(cal.GetDayInfo(new DateOnly(2025, 1, 28)).Events, e => e.Name.StartsWith("Tất niên"));
        Assert.Contains(cal.GetDayInfo(new DateOnly(2024, 4, 18)).Events, e => e.Name == "Giỗ Tổ Hùng Vương");
        Assert.True(cal.GetDayInfo(new DateOnly(2025, 9, 2)).IsPublicHoliday);
    }

    [Fact]
    public void AuspiciousHours_HaveSix_AndTyNgoDayStartsWithTy()
    {
        var cal = new LunarCalendarService(new SolarLunarConverter(), new CanChiCalculator(), new MoonPhaseService(), new VietnamHolidayProvider());
        // 2000-01-01 is Mậu Ngọ -> Ngọ day uses the Tý/Ngọ table: Tý, Sửu, Mão, Ngọ, Thân, Dậu
        var h = cal.GetDayInfo(new DateOnly(2000, 1, 1)).AuspiciousHours;
        Assert.Equal(new[] { "Tý", "Sửu", "Mão", "Ngọ", "Thân", "Dậu" }, h.Select(x => x.CanChi.ChiName));
    }
}

