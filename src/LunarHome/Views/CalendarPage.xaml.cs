using LunarHome.ViewModels;

namespace LunarHome.Views;

public partial class CalendarPage : ContentPage
{
    private readonly CalendarViewModel _vm;

    public CalendarPage(CalendarViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
        _vm.MonthChanged += OnMonthChanged;
        _vm.SelectionChanged += OnSelectionChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _vm.RefreshIfDateChanged();
        // Glass cards fade in gently on first show.
        Root.Opacity = 0;
        await Root.FadeToAsync(1, 220, Easing.CubicOut);
    }

    private void OnDayTapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: DayCellViewModel cell })
            _vm.SelectDayCommand.Execute(cell);
    }

    private async void OnMonthChanged(object? sender, int direction)
    {
        if (direction == 0) return;
        DayGrid.Opacity = 0.25;
        DayGrid.TranslationX = 36 * direction;
        await Task.WhenAll(DayGrid.FadeToAsync(1, 180, Easing.CubicOut), DayGrid.TranslateToAsync(0, 0, 180, Easing.CubicOut));
    }

    private async void OnSelectionChanged(object? sender, EventArgs e)
    {
        SummaryCard.Opacity = 0.55;
        SummaryCard.TranslationY = 6;
        await Task.WhenAll(SummaryCard.FadeToAsync(1, 160, Easing.CubicOut), SummaryCard.TranslateToAsync(0, 0, 160, Easing.CubicOut));
    }
}
