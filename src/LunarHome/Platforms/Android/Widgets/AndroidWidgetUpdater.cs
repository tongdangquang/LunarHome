using Android.Content;
using LunarHome.Services;

namespace LunarHome.Platforms.Android.Widgets;

public sealed class AndroidWidgetUpdater : IWidgetUpdater
{
    public void RequestUpdate() => LunarWidgetProvider.UpdateAll(global::Android.App.Application.Context);
}
