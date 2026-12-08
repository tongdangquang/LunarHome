using Android.App;
using Android.Content;

namespace LunarHome.Platforms.Android.Widgets;

/// <summary>Handles reboot, app upgrade, date/time/timezone changes and the midnight alarm.</summary>
[BroadcastReceiver(Name = "com.quangtd.lunarhome.WidgetEventReceiver", Enabled = true, Exported = false)]
[IntentFilter(new[]
{
    Intent.ActionBootCompleted,
    Intent.ActionMyPackageReplaced,
    Intent.ActionDateChanged,
    Intent.ActionTimeChanged,
    Intent.ActionTimezoneChanged,
    WidgetScheduler.ActionMidnight,
})]
public class WidgetEventReceiver : BroadcastReceiver
{
    public override void OnReceive(Context? context, Intent? intent)
    {
        if (context is null) return;
        LunarWidgetProvider.UpdateAll(context); // also re-arms the midnight alarm
    }
}
