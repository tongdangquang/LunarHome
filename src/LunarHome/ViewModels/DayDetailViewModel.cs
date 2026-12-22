using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LunarHome.Core.Interfaces;
using LunarHome.Services;

namespace LunarHome.ViewModels;

public sealed partial class DayDetailViewModel : ObservableObject, IQueryAttributable
{
    private readonly ILunarCalendarService _calendar;
    private readonly IAppNavigator _navigator;
    private DateOnly _date;

    public DayDetailViewModel(ILunarCalendarService calendar, IAppNavigator navigator)
    {
        _calendar = calendar;
        _navigator = navigator;
        _date = DateOnly.FromDateTime(DateTime.Now);
        Load();
    }

    // Trim-safe replacement for [QueryProperty]: Shell passes the route query ("?date=yyyy-MM-dd") here.
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("date", out var raw) &&
            DateOnly.TryParseExact(raw?.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
        {
            _date = d;
            Load();
        }
    }

    [ObservableProperty] private DayPresentation _day = null!;
    [ObservableProperty] private IReadOnlyList<string> _auspiciousHours = Array.Empty<string>();
    [ObservableProperty] private double _moonElongation;

    private void Load()
    {
        var info = _calendar.GetDayInfo(_date);
        Day = DayPresentation.From(info);
        AuspiciousHours = info.AuspiciousHours.Select(h => $"{h.CanChi}\n{h.TimeRange}").ToList();
        MoonElongation = info.Moon.ElongationDegrees;
    }

    [RelayCommand] private void PreviousDay() { _date = _date.AddDays(-1); Load(); }
    [RelayCommand] private void NextDay() { _date = _date.AddDays(1); Load(); }
    [RelayCommand] private void Today() { _date = DateOnly.FromDateTime(DateTime.Now); Load(); }
    [RelayCommand] private Task Back() => _navigator.GoBackAsync();
}

