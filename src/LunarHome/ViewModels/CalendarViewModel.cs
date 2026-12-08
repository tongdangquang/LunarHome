using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LunarHome.Core.Interfaces;
using LunarHome.Core.Models;
using LunarHome.Services;

namespace LunarHome.ViewModels;

public sealed partial class CalendarViewModel : ObservableObject
{
    private readonly ILunarCalendarService _calendar;
    private readonly IAppNavigator _navigator;
    private readonly TimeProvider _clock;
    private DateOnly _today;

    public CalendarViewModel(ILunarCalendarService calendar, IAppNavigator navigator, TimeProvider clock)
    {
        _calendar = calendar;
        _navigator = navigator;
        _clock = clock;
        _today = Today();
        // The current date is selected automatically when the app opens.
        _selected = DayPresentation.From(_calendar.GetDayInfo(_today));
        DisplayYear = _today.Year;
        DisplayMonth = _today.Month;
        BuildMonth();
    }

    public static string[] WeekdayHeaders { get; } = { "T2", "T3", "T4", "T5", "T6", "T7", "CN" };

    /// <summary>Raised after the grid was rebuilt; argument is the navigation direction (-1 back, +1 forward, 0 none).</summary>
    public event EventHandler<int>? MonthChanged;
    /// <summary>Raised when another day is selected, for the subtle summary transition.</summary>
    public event EventHandler? SelectionChanged;

    [ObservableProperty] private int _displayYear;
    [ObservableProperty] private int _displayMonth;
    [ObservableProperty] private string _monthTitle = "";
    [ObservableProperty] private string _lunarRangeLine = "";
    [ObservableProperty] private ObservableCollection<DayCellViewModel> _cells = new();
    [ObservableProperty] private DayPresentation _selected;
    [ObservableProperty] private bool _isTodaySelected = true;

    private DateOnly Today() => DateOnly.FromDateTime(_clock.GetLocalNow().DateTime);

    /// <summary>Called when the page appears: handles the app staying open across midnight.</summary>
    public void RefreshIfDateChanged()
    {
        var now = Today();
        if (now == _today) return;
        _today = now;
        DisplayYear = now.Year;
        DisplayMonth = now.Month;
        BuildMonth();
        SelectDate(now);
    }

    [RelayCommand]
    private void PreviousMonth() => ShiftMonth(-1);

    [RelayCommand]
    private void NextMonth() => ShiftMonth(1);

    [RelayCommand]
    private void GoToToday()
    {
        _today = Today();
        bool sameMonth = DisplayYear == _today.Year && DisplayMonth == _today.Month;
        DisplayYear = _today.Year;
        DisplayMonth = _today.Month;
        BuildMonth(sameMonth ? 0 : 1);
        SelectDate(_today);
    }

    [RelayCommand]
    private void SelectDay(DayCellViewModel? cell)
    {
        if (cell is null) return;
        var date = cell.Info.Solar;
        if (date.Year != DisplayYear || date.Month != DisplayMonth)
        {
            int dir = new DateOnly(date.Year, date.Month, 1) > new DateOnly(DisplayYear, DisplayMonth, 1) ? 1 : -1;
            DisplayYear = date.Year;
            DisplayMonth = date.Month;
            BuildMonth(dir);
        }
        SelectDate(date);
    }

    [RelayCommand]
    private Task OpenDetail() => _navigator.GoToDayDetailAsync(Selected.Day.Solar);

    private void ShiftMonth(int delta)
    {
        var first = new DateOnly(DisplayYear, DisplayMonth, 1).AddMonths(delta);
        DisplayYear = first.Year;
        DisplayMonth = first.Month;
        BuildMonth(delta);
        // Keep the selection meaningful: same day-of-month when possible.
        var current = Selected.Day.Solar;
        int day = Math.Min(current.Day, DateTime.DaysInMonth(first.Year, first.Month));
        SelectDate(new DateOnly(first.Year, first.Month, day));
    }

    private void SelectDate(DateOnly date)
    {
        foreach (var c in Cells) c.IsSelected = c.Info.Solar == date;
        var info = Cells.FirstOrDefault(c => c.Info.Solar == date)?.Info ?? _calendar.GetDayInfo(date);
        Selected = DayPresentation.From(info);
        IsTodaySelected = date == _today;
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Builds the 6×7 grid (Monday first) including leading/trailing days of neighbouring months.</summary>
    private void BuildMonth(int direction = 0)
    {
        var first = new DateOnly(DisplayYear, DisplayMonth, 1);
        int offset = ((int)first.DayOfWeek + 6) % 7; // Monday = 0
        var start = first.AddDays(-offset);
        var selectedDate = Selected.Day.Solar;

        var list = new List<DayCellViewModel>(42);
        for (int i = 0; i < 42; i++)
        {
            var d = start.AddDays(i);
            var cell = new DayCellViewModel(_calendar.GetDayInfo(d), d == _today, d.Month != DisplayMonth)
            {
                IsSelected = d == selectedDate,
            };
            list.Add(cell);
        }
        Cells = new ObservableCollection<DayCellViewModel>(list);

        MonthTitle = $"Tháng {DisplayMonth}, {DisplayYear}";
        var inMonth = list.Where(c => !c.IsOtherMonth).Select(c => c.Info.Lunar).ToList();
        var a = inMonth.First();
        var b = inMonth.Last();
        string Fmt(LunarDate l) => $"{l.Month}{(l.IsLeapMonth ? " nhuận" : "")}";
        LunarRangeLine = a.Month == b.Month && a.IsLeapMonth == b.IsLeapMonth
            ? $"Âm lịch: tháng {Fmt(a)} · {list.First(c => !c.IsOtherMonth).Info.YearCanChi}"
            : $"Âm lịch: tháng {Fmt(a)} – {Fmt(b)} · {list.First(c => !c.IsOtherMonth).Info.YearCanChi}";
        MonthChanged?.Invoke(this, direction);
    }
}
