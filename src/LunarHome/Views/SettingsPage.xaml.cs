using LunarHome.Core.Enums;
using LunarHome.ViewModels;

namespace LunarHome.Views;

public partial class SettingsPage : ContentPage
{
    private readonly SettingsViewModel _vm;
    private readonly Dictionary<WidgetBackgroundStyle, Border> _swatches;

    public SettingsPage(SettingsViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
        _swatches = new Dictionary<WidgetBackgroundStyle, Border>
        {
            [WidgetBackgroundStyle.Glass] = SwatchGlass,
            [WidgetBackgroundStyle.Aurora] = Swatch0,
            [WidgetBackgroundStyle.Midnight] = Swatch1,
            [WidgetBackgroundStyle.Emerald] = Swatch2,
            [WidgetBackgroundStyle.Lavender] = Swatch3,
        };
        _vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(SettingsViewModel.BackgroundStyle)) HighlightSwatch();
        };
        HighlightSwatch();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        Root.Opacity = 0;
        await Root.FadeToAsync(1, 220, Easing.CubicOut);
    }

    private void HighlightSwatch()
    {
        foreach (var (style, border) in _swatches)
        {
            bool on = style == _vm.BackgroundStyle;
            border.Stroke = on ? new SolidColorBrush(Color.FromArgb("#63D9C6")) : new SolidColorBrush(Color.FromArgb("#599FB8D4"));
            border.StrokeThickness = on ? 2.5 : 1.5;
        }
    }
}
