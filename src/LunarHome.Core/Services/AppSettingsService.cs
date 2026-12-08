using LunarHome.Core.Enums;
using LunarHome.Core.Interfaces;
using LunarHome.Core.Models;

namespace LunarHome.Core.Services;

/// <summary>Typed settings persisted as individual keys in an <see cref="ISettingsStore"/>.</summary>
public sealed class AppSettingsService : ISettingsService
{
    private const string Prefix = "settings.";
    private readonly ISettingsStore _store;
    private readonly object _gate = new();

    public event EventHandler<AppSettings>? Changed;

    public AppSettingsService(ISettingsStore store) => _store = store;

    /// <summary>Always re-read from the store when not cached by this instance (the widget process may have a separate instance).</summary>
    public AppSettings Current => Load();

    public void Save(AppSettings s)
    {
        lock (_gate)
        {
            Put("showLunarMonth", s.ShowLunarMonth);
            Put("showGregorian", s.ShowGregorianDate);
            Put("showWeekday", s.ShowWeekday);
            Put("showCanChi", s.ShowCanChi);
            Put("showMoon", s.ShowMoonPhase);
            Put("showSolarTerm", s.ShowSolarTerm);
            _store.Set(Prefix + "bg", ((int)s.BackgroundStyle).ToString());
            _store.Set(Prefix + "opacity", Math.Clamp(s.WidgetOpacityPercent, 40, 100).ToString());
            _store.Set(Prefix + "gregFmt", ((int)s.GregorianFormat).ToString());
            _store.Set(Prefix + "lunarFmt", ((int)s.LunarFormat).ToString());
        }
        Changed?.Invoke(this, Load());
    }

    private AppSettings Load()
    {
        var d = new AppSettings();
        return new AppSettings
        {
            ShowLunarMonth = Bool("showLunarMonth", d.ShowLunarMonth),
            ShowGregorianDate = Bool("showGregorian", d.ShowGregorianDate),
            ShowWeekday = Bool("showWeekday", d.ShowWeekday),
            ShowCanChi = Bool("showCanChi", d.ShowCanChi),
            ShowMoonPhase = Bool("showMoon", d.ShowMoonPhase),
            ShowSolarTerm = Bool("showSolarTerm", d.ShowSolarTerm),
            BackgroundStyle = Enum<WidgetBackgroundStyle>("bg", d.BackgroundStyle),
            WidgetOpacityPercent = Math.Clamp(Int("opacity", d.WidgetOpacityPercent), 40, 100),
            GregorianFormat = Enum<GregorianDateFormat>("gregFmt", d.GregorianFormat),
            LunarFormat = Enum<LunarDateFormat>("lunarFmt", d.LunarFormat),
        };
    }

    private void Put(string key, bool v) => _store.Set(Prefix + key, v ? "1" : "0");
    private bool Bool(string key, bool def) => _store.Get(Prefix + key) is { } s ? s == "1" : def;
    private int Int(string key, int def) => int.TryParse(_store.Get(Prefix + key), out var v) ? v : def;
    private T Enum<T>(string key, T def) where T : struct, Enum
        => int.TryParse(_store.Get(Prefix + key), out var v) && System.Enum.IsDefined(typeof(T), v)
            ? (T)(object)v : def;
}

/// <summary>In-memory store for tests and previews.</summary>
public sealed class InMemorySettingsStore : ISettingsStore
{
    private readonly Dictionary<string, string> _data = new();
    public string? Get(string key) => _data.TryGetValue(key, out var v) ? v : null;
    public void Set(string key, string value) => _data[key] = value;
}


