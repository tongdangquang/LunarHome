using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.View;
using LunarHome.Platforms.Android.Widgets;
using LunarHome.Services;

namespace LunarHome;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        // Pearl-white UI: always use dark system-bar icons, whatever the system theme is.
        var window = Window!;
        var controller = WindowCompat.GetInsetsController(window, window.DecorView)!;
        controller.AppearanceLightStatusBars = true;
        controller.AppearanceLightNavigationBars = true;
        HandleIntent(Intent);
    }

    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        HandleIntent(intent);
    }

    protected override void OnResume()
    {
        base.OnResume();
        // Opening the app refreshes the widget (also re-arms the midnight alarm).
        LunarWidgetProvider.UpdateAll(this);
    }

    private static void HandleIntent(Intent? intent)
    {
        if (intent?.Action != WidgetRenderer.ActionOpenDay) return;
        var text = intent.GetStringExtra(WidgetRenderer.ExtraDate);
        if (DateOnly.TryParseExact(text, "yyyy-MM-dd", out var date))
            IPlatformApplication.Current?.Services.GetService<IAppLaunchRouter>()?.OnDateRequested(date);
    }
}

