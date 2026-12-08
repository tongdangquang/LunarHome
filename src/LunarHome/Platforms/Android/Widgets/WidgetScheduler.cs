using Android.App;
using Android.Content;
using Android.OS;

namespace LunarHome.Platforms.Android.Widgets;

internal static class WidgetScheduler
{
    public const string ActionMidnight = "com.quangtd.lunarhome.ACTION_MIDNIGHT";

    private static PendingIntent Pending(Context context)
    {
        var intent = new Intent(context, typeof(WidgetEventReceiver)).SetAction(ActionMidnight);
        return PendingIntent.GetBroadcast(context, 1, intent, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable)!;
    }

    /// <summary>Schedules a single alarm shortly after the next local midnight. One alarm per day, re-armed on each fire.</summary>
    public static void ScheduleNextMidnight(Context context)
    {
        var alarm = (AlarmManager?)context.GetSystemService(Context.AlarmService);
        if (alarm is null) return;
        var nextMidnight = DateTime.Today.AddDays(1).AddSeconds(2);
        long triggerMs = new DateTimeOffset(nextMidnight).ToUnixTimeMilliseconds();
        var pi = Pending(context);

        // USE_EXACT_ALARM (calendar-type app) makes exact alarms available without a user prompt on Android 13+.
        bool canExact = !OperatingSystem.IsAndroidVersionAtLeast(31) || alarm.CanScheduleExactAlarms();
        if (canExact) alarm.SetExactAndAllowWhileIdle(AlarmType.RtcWakeup, triggerMs, pi);
        else alarm.SetAndAllowWhileIdle(AlarmType.RtcWakeup, triggerMs, pi);
    }

    public static void Cancel(Context context)
    {
        var alarm = (AlarmManager?)context.GetSystemService(Context.AlarmService);
        alarm?.Cancel(Pending(context));
    }
}

