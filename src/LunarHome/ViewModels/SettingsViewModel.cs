using CommunityToolkit.Mvvm.ComponentModel;
using LunarHome.Core.Enums;
using LunarHome.Core.Interfaces;
using LunarHome.Core.Models;
using LunarHome.Services;

namespace LunarHome.ViewModels;

public sealed record Option<T>(string Label, T Value);

/// <summary>Settings are saved automatically (debounced) and the widget is refreshed on every change.</summary>
public sealed partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settings;
    private readonly IWidgetUpdater _widget;
    private CancellationTokenSource? _debounce;
    private bool _loading = true;

    public SettingsViewModel(ISettingsService settings, IWidgetUpdater widget)
    {
        _settings = settings;
        _widget = widget;
        var s = settings.Current;
        ShowLunarMonth = s.ShowLunarMonth;
        ShowGregorianDate = s.ShowGregorianDate;
        ShowWeekday = s.ShowWeekday;
        ShowCanChi = s.ShowCanChi;
        ShowMoonPhase = s.ShowMoonPhase;
        ShowSolarTerm = s.ShowSolarTerm;
        OpacityPercent = s.WidgetOpacityPercent;
        BackgroundStyle = s.BackgroundStyle;
        SelectedGregorianFormat = GregorianFormats.First(o => o.Value == s.GregorianFormat);
        SelectedLunarFormat = LunarFormats.First(o => o.Value == s.LunarFormat);
        _loading = false;
    }

    public IReadOnlyList<Option<GregorianDateFormat>> GregorianFormats { get; } = new[]
    {
        new Option<GregorianDateFormat>("08/12/2026", GregorianDateFormat.Numeric),
        new Option<GregorianDateFormat>("8 tháng 12", GregorianDateFormat.DayMonth),
        new Option<GregorianDateFormat>("8 tháng 12, 2026", GregorianDateFormat.Long),
    };

    public IReadOnlyList<Option<LunarDateFormat>> LunarFormats { get; } = new[]
    {
        new Option<LunarDateFormat>("Tháng Mười", LunarDateFormat.MonthName),
        new Option<LunarDateFormat>("Tháng 10", LunarDateFormat.Numeric),
    };

    public IReadOnlyList<Option<WidgetBackgroundStyle>> BackgroundStyles { get; } = new[]
    {
        new Option<WidgetBackgroundStyle>("Kính trắng", WidgetBackgroundStyle.Glass),
        new Option<WidgetBackgroundStyle>("Cực quang", WidgetBackgroundStyle.Aurora),
        new Option<WidgetBackgroundStyle>("Nửa đêm", WidgetBackgroundStyle.Midnight),
        new Option<WidgetBackgroundStyle>("Ngọc lục bảo", WidgetBackgroundStyle.Emerald),
        new Option<WidgetBackgroundStyle>("Oải hương", WidgetBackgroundStyle.Lavender),
    };

    [ObservableProperty] private bool _showLunarMonth;
    [ObservableProperty] private bool _showGregorianDate;
    [ObservableProperty] private bool _showWeekday;
    [ObservableProperty] private bool _showCanChi;
    [ObservableProperty] private bool _showMoonPhase;
    [ObservableProperty] private bool _showSolarTerm;
    [ObservableProperty] private double _opacityPercent;
    [ObservableProperty] private WidgetBackgroundStyle _backgroundStyle;
    [ObservableProperty] private Option<GregorianDateFormat> _selectedGregorianFormat = null!;
    [ObservableProperty] private Option<LunarDateFormat> _selectedLunarFormat = null!;

    public string OpacityLabel => $"Độ trong suốt nền: {(int)OpacityPercent}%";

    partial void OnShowLunarMonthChanged(bool value) => QueueSave();
    partial void OnShowGregorianDateChanged(bool value) => QueueSave();
    partial void OnShowWeekdayChanged(bool value) => QueueSave();
    partial void OnShowCanChiChanged(bool value) => QueueSave();
    partial void OnShowMoonPhaseChanged(bool value) => QueueSave();
    partial void OnShowSolarTermChanged(bool value) => QueueSave();
    partial void OnBackgroundStyleChanged(WidgetBackgroundStyle value) => QueueSave();
    partial void OnSelectedGregorianFormatChanged(Option<GregorianDateFormat> value) => QueueSave();
    partial void OnSelectedLunarFormatChanged(Option<LunarDateFormat> value) => QueueSave();
    partial void OnOpacityPercentChanged(double value)
    {
        OnPropertyChanged(nameof(OpacityLabel));
        QueueSave();
    }

    [CommunityToolkit.Mvvm.Input.RelayCommand]
    private void SelectBackground(WidgetBackgroundStyle style) => BackgroundStyle = style;

    private async void QueueSave()
    {
        if (_loading) return;
        _debounce?.Cancel();
        var cts = _debounce = new CancellationTokenSource();
        try
        {
            await Task.Delay(250, cts.Token); // coalesce slider drags
            _settings.Save(new AppSettings
            {
                ShowLunarMonth = ShowLunarMonth,
                ShowGregorianDate = ShowGregorianDate,
                ShowWeekday = ShowWeekday,
                ShowCanChi = ShowCanChi,
                ShowMoonPhase = ShowMoonPhase,
                ShowSolarTerm = ShowSolarTerm,
                BackgroundStyle = BackgroundStyle,
                WidgetOpacityPercent = (int)Math.Round(OpacityPercent),
                GregorianFormat = SelectedGregorianFormat.Value,
                LunarFormat = SelectedLunarFormat.Value,
            });
            _widget.RequestUpdate();
        }
        catch (OperationCanceledException) { }
    }
}
