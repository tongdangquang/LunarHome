using Android.Content;
using LunarHome.Core.Interfaces;
using LunarHome.Core.Services;

namespace LunarHome.Platforms.Android.Widgets;

/// <summary>
/// The widget may run in a freshly started process before the MAUI app/DI container exists,
/// so it composes the SAME Core services directly (no duplicated calendar logic).
/// </summary>
internal static class WidgetServices
{
    private static readonly Lazy<ILunarCalendarService> LazyCalendar = new(() => new LunarCalendarService(
        new SolarLunarConverter(), new CanChiCalculator(), new MoonPhaseService(), new VietnamHolidayProvider()));

    public static ILunarCalendarService Calendar => LazyCalendar.Value;

    public static ISettingsService Settings(Context context) => new AppSettingsService(new AndroidSettingsStore(context));
}
