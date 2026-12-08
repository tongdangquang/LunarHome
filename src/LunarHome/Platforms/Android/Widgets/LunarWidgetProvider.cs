using Android.App;
using Android.Appwidget;
using Android.Content;
using Android.OS;

namespace LunarHome.Platforms.Android.Widgets;

/// <summary>
/// Home-screen widget provider. Updates are event-driven (no polling):
///  - system calls OnUpdate when the widget is added / on its (hourly, system-batched) safety-net period,
///  - an alarm at local midnight flips the date,
///  - WidgetEventReceiver reacts to boot, date/time/timezone changes and app upgrades,
///  - the app triggers a refresh when opened and when settings change.
/// </summary>
[BroadcastReceiver(Name = "com.quangtd.lunarhome.LunarWidgetProvider", Label = "Lịch âm LunarHome", Exported = true)]
[IntentFilter(new[] { AppWidgetManager.ActionAppwidgetUpdate })]
[MetaData(AppWidgetManager.MetaDataAppwidgetProvider, Resource = "@xml/lunar_widget_info")]
public class LunarWidgetProvider : AppWidgetProvider
{
    public override void OnUpdate(Context? context, AppWidgetManager? appWidgetManager, int[]? appWidgetIds)
    {
        if (context is null || appWidgetManager is null || appWidgetIds is null) return;
        foreach (var id in appWidgetIds) UpdateOne(context, appWidgetManager, id);
        WidgetScheduler.ScheduleNextMidnight(context);
    }

    // Called when the user resizes the widget: pick the layout that fits the new size.
    public override void OnAppWidgetOptionsChanged(Context? context, AppWidgetManager? appWidgetManager, int appWidgetId, Bundle? newOptions)
    {
        if (context is null || appWidgetManager is null) return;
        appWidgetManager.UpdateAppWidget(appWidgetId, WidgetRenderer.Build(context, newOptions));
    }

    public override void OnEnabled(Context? context)
    {
        base.OnEnabled(context);
        if (context != null) WidgetScheduler.ScheduleNextMidnight(context);
    }

    public override void OnDisabled(Context? context)
    {
        base.OnDisabled(context);
        if (context != null) WidgetScheduler.Cancel(context);
    }

    private static void UpdateOne(Context context, AppWidgetManager manager, int id)
        => manager.UpdateAppWidget(id, WidgetRenderer.Build(context, manager.GetAppWidgetOptions(id)));

    /// <summary>Redraw every placed instance. Safe to call from anywhere (app, receivers).</summary>
    public static void UpdateAll(Context context)
    {
        var manager = AppWidgetManager.GetInstance(context)!;
        var component = new ComponentName(context, Java.Lang.Class.FromType(typeof(LunarWidgetProvider)));
        var ids = manager.GetAppWidgetIds(component);
        if (ids == null || ids.Length == 0) return;
        foreach (var id in ids) UpdateOne(context, manager, id);
        WidgetScheduler.ScheduleNextMidnight(context);
    }
}
