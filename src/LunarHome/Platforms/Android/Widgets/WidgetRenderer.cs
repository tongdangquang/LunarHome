using Android.App;
using Android.Appwidget;
using Android.Content;
using Android.OS;
using Android.Views;
using Android.Widget;
using LunarHome.Core.Enums;
using LunarHome.Core.Services;
using Res = LunarHome.Resource;

namespace LunarHome.Platforms.Android.Widgets;

/// <summary>Builds the RemoteViews for one widget instance from the shared Core logic + shared settings.</summary>
internal static class WidgetRenderer
{
    public const string ActionOpenDay = "com.quangtd.lunarhome.OPEN_DAY";
    public const string ExtraDate = "date";

    /// <summary>Below this width (dp) the compact layout is used.</summary>
    private const int CompactWidthDp = 230;
    /// <summary>Below this height (dp) (a single launcher cell row, e.g. 4x1) the one-line row layout is used.</summary>
    private const int RowHeightDp = 90;

    public static RemoteViews Build(Context context, Bundle? options)
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        var day = WidgetServices.Calendar.GetDayInfo(today);
        var settings = WidgetServices.Settings(context).Current;
        var content = WidgetContentBuilder.Build(day, settings);

        int widthDp = options?.GetInt(AppWidgetManager.OptionAppwidgetMinWidth) ?? 0;
        int heightDp = options?.GetInt(AppWidgetManager.OptionAppwidgetMinHeight) ?? 0;
        bool row = heightDp == 0 || heightDp < RowHeightDp;      // default / 4x1
        bool compact = !row && widthDp > 0 && widthDp < CompactWidthDp;
        int layout = row ? Res.Layout.widget_lunar_row : compact ? Res.Layout.widget_lunar_compact : Res.Layout.widget_lunar_wide;
        var views = new RemoteViews(context.PackageName, layout);

        // Glass background (style + user opacity).
        views.SetImageViewResource(Res.Id.widget_bg, settings.BackgroundStyle switch
        {
            WidgetBackgroundStyle.Glass => Res.Drawable.widget_bg_glass,
            WidgetBackgroundStyle.Midnight => Res.Drawable.widget_bg_midnight,
            WidgetBackgroundStyle.Emerald => Res.Drawable.widget_bg_emerald,
            WidgetBackgroundStyle.Lavender => Res.Drawable.widget_bg_lavender,
            _ => Res.Drawable.widget_bg_aurora,
        });
        bool light = settings.BackgroundStyle == WidgetBackgroundStyle.Glass;
        var pal = light ? Palette.Glass : Palette.Dark;
        views.SetInt(Res.Id.widget_bg, "setImageAlpha", (int)Math.Round(settings.WidgetOpacityPercent / 100.0 * 255));

        // Lunar day: accent colour on the 1st and 15th.
        views.SetTextViewText(Res.Id.lunar_day, content.LunarDay);
        views.SetTextColor(Res.Id.lunar_day, ParseColor(content.IsSpecialLunarDay ? pal.Accent : pal.Primary));
        views.SetTextColor(Res.Id.lunar_month, ParseColor(pal.Month));
        views.SetTextColor(Res.Id.weekday, ParseColor(pal.Primary));
        views.SetTextColor(Res.Id.gregorian, ParseColor(pal.Secondary));
        views.SetTextColor(Res.Id.canchi_day, ParseColor(pal.Accent));
        views.SetTextColor(Res.Id.canchi_my, ParseColor(pal.Secondary));
        views.SetTextColor(Res.Id.extra, ParseColor(pal.Extra));
        if (row) views.SetInt(Res.Id.divider, "setBackgroundColor", ParseColor(pal.Divider).ToArgb());

        SetText(views, Res.Id.lunar_month, content.LunarMonth);
        SetText(views, Res.Id.weekday, content.Weekday);
        SetText(views, Res.Id.gregorian, content.Gregorian);
        SetText(views, Res.Id.canchi_day, row ? content.CanChiShort : content.CanChiDay);
        SetText(views, Res.Id.canchi_my, row ? null : content.CanChiMonthYear);
        views.SetViewVisibility(Res.Id.extra, ViewStates.Gone); // no extra line (holiday / solar term) on the widget

        if (content.ShowMoon)
        {
            views.SetViewVisibility(Res.Id.moon, ViewStates.Visible);
            views.SetImageViewBitmap(Res.Id.moon, MoonBitmapRenderer.Render(day.Moon.ElongationDegrees));
        }
        else
        {
            views.SetViewVisibility(Res.Id.moon, ViewStates.Gone);
        }

        // Tap → open today's detail screen.
        var intent = new Intent(context, typeof(MainActivity))
            .SetAction(ActionOpenDay)
            .PutExtra(ExtraDate, today.ToString("yyyy-MM-dd"))
            .SetFlags(ActivityFlags.NewTask | ActivityFlags.SingleTop | ActivityFlags.ClearTop);
        var pending = PendingIntent.GetActivity(context, 0, intent, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);
        views.SetOnClickPendingIntent(Res.Id.widget_root, pending);
        return views;
    }

    private static global::Android.Graphics.Color ParseColor(string hex) => global::Android.Graphics.Color.ParseColor(hex);

    private sealed record Palette(string Primary, string Month, string Secondary, string Accent, string Extra, string Divider)
    {
        public static readonly Palette Dark = new("#FFFFFF", "#C8DCEBFA", "#E6DCEBFA", "#63D9C6", "#B7A8F2", "#2ADCEBFA");
        public static readonly Palette Glass = new("#0B2447", "#2C4A6B", "#35506E", "#066B6F", "#5A48B8", "#330B2447");
    }

    private static void SetText(RemoteViews views, int id, string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            views.SetViewVisibility(id, ViewStates.Gone);
        }
        else
        {
            views.SetViewVisibility(id, ViewStates.Visible);
            views.SetTextViewText(id, text);
        }
    }
}


