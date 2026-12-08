using LunarHome.Core.Interfaces;
using LunarHome.Core.Services;
using LunarHome.Services;
using LunarHome.ViewModels;
using LunarHome.Views;
using Microsoft.Extensions.Logging;

namespace LunarHome;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        var s = builder.Services;

        // Core calendar logic (shared with the Android widget)
        s.AddSingleton<ISolarLunarConverter, SolarLunarConverter>();
        s.AddSingleton<ICanChiCalculator, CanChiCalculator>();
        s.AddSingleton<IMoonPhaseService, MoonPhaseService>();
        s.AddSingleton<IHolidayProvider, VietnamHolidayProvider>();
        s.AddSingleton<ILunarCalendarService, LunarCalendarService>();
        s.AddSingleton<ISettingsService, AppSettingsService>();
        s.AddSingleton(TimeProvider.System);

        // App services
        s.AddSingleton<ShellNavigator>();
        s.AddSingleton<IAppNavigator>(sp => sp.GetRequiredService<ShellNavigator>());
        s.AddSingleton<IAppLaunchRouter>(sp => sp.GetRequiredService<ShellNavigator>());
#if ANDROID
        s.AddSingleton<ISettingsStore>(_ => new Platforms.Android.AndroidSettingsStore(Android.App.Application.Context));
        s.AddSingleton<IWidgetUpdater, Platforms.Android.Widgets.AndroidWidgetUpdater>();
#endif

        // UI
        s.AddSingleton<AppShell>();
        s.AddTransient<CalendarViewModel>();
        s.AddTransient<DayDetailViewModel>();
        s.AddTransient<MoonViewModel>();
        s.AddTransient<SettingsViewModel>();
        s.AddTransient<CalendarPage>();
        s.AddTransient<DayDetailPage>();
        s.AddTransient<MoonPage>();
        s.AddTransient<SettingsPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }


}

