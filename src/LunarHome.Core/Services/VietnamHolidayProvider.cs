using LunarHome.Core.Enums;
using LunarHome.Core.Interfaces;
using LunarHome.Core.Models;

namespace LunarHome.Core.Services;

/// <summary>
/// Vietnamese public holidays, commemorations and traditional lunar festivals.
/// Rule-based (fixed Gregorian or fixed lunar dates) — nothing is hardcoded per year.
/// Not covered: one-off government decisions (e.g. an extra day off around 2/9, or holiday swaps).
/// </summary>
public sealed class VietnamHolidayProvider : IHolidayProvider
{
    private static readonly Dictionary<(int Day, int Month), CalendarEvent> Gregorian = new()
    {
        [(1, 1)] = new("Tết Dương lịch", CalendarEventKind.PublicHoliday),
        [(3, 2)] = new("Thành lập Đảng Cộng sản Việt Nam", CalendarEventKind.Commemoration),
        [(14, 2)] = new("Lễ Tình nhân", CalendarEventKind.Commemoration),
        [(8, 3)] = new("Quốc tế Phụ nữ", CalendarEventKind.Commemoration),
        [(30, 4)] = new("Giải phóng miền Nam", CalendarEventKind.PublicHoliday),
        [(1, 5)] = new("Quốc tế Lao động", CalendarEventKind.PublicHoliday),
        [(1, 6)] = new("Quốc tế Thiếu nhi", CalendarEventKind.Commemoration),
        [(2, 9)] = new("Quốc khánh", CalendarEventKind.PublicHoliday),
        [(20, 10)] = new("Phụ nữ Việt Nam", CalendarEventKind.Commemoration),
        [(20, 11)] = new("Nhà giáo Việt Nam", CalendarEventKind.Commemoration),
        [(22, 12)] = new("Quân đội Nhân dân Việt Nam", CalendarEventKind.Commemoration),
        [(24, 12)] = new("Đêm Giáng sinh", CalendarEventKind.Commemoration),
        [(25, 12)] = new("Lễ Giáng sinh", CalendarEventKind.Commemoration),
    };

    // Lunar (day, month) – never leap months.
    private static readonly Dictionary<(int Day, int Month), CalendarEvent> Lunar = new()
    {
        [(1, 1)] = new("Tết Nguyên Đán (Mùng 1)", CalendarEventKind.PublicHoliday),
        [(2, 1)] = new("Tết Nguyên Đán (Mùng 2)", CalendarEventKind.PublicHoliday),
        [(3, 1)] = new("Tết Nguyên Đán (Mùng 3)", CalendarEventKind.PublicHoliday),
        [(4, 1)] = new("Tết Nguyên Đán (Mùng 4)", CalendarEventKind.PublicHoliday),
        [(15, 1)] = new("Tết Nguyên Tiêu (Rằm tháng Giêng)", CalendarEventKind.Traditional),
        [(3, 3)] = new("Tết Hàn Thực", CalendarEventKind.Traditional),
        [(10, 3)] = new("Giỗ Tổ Hùng Vương", CalendarEventKind.PublicHoliday),
        [(15, 4)] = new("Lễ Phật Đản", CalendarEventKind.Traditional),
        [(5, 5)] = new("Tết Đoan Ngọ", CalendarEventKind.Traditional),
        [(15, 7)] = new("Lễ Vu Lan", CalendarEventKind.Traditional),
        [(15, 8)] = new("Tết Trung Thu", CalendarEventKind.Traditional),
        [(9, 9)] = new("Tết Trùng Cửu", CalendarEventKind.Traditional),
        [(23, 12)] = new("Ông Táo chầu trời", CalendarEventKind.Traditional),
    };

    private static readonly CalendarEvent NewYearEve = new("Tất niên (30 Tết)", CalendarEventKind.PublicHoliday);

    public IReadOnlyList<CalendarEvent> GetEvents(DateOnly solar, LunarDate lunar, ISolarLunarConverter converter)
    {
        var list = new List<CalendarEvent>(2);
        if (Gregorian.TryGetValue((solar.Day, solar.Month), out var g)) list.Add(g);
        if (!lunar.IsLeapMonth && Lunar.TryGetValue((lunar.Day, lunar.Month), out var l)) list.Add(l);

        // Last day of lunar year (29 or 30 of month 12) is the day before Mùng 1 Tết.
        if (!lunar.IsLeapMonth && lunar.Month == 12 && lunar.Day >= 29)
        {
            var next = converter.ToLunar(solar.AddDays(1));
            if (next.Day == 1 && next.Month == 1) list.Add(NewYearEve);
        }
        return list;
    }
}
