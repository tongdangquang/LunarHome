using LunarHome.ViewModels;

namespace LunarHome.Views;

public partial class MoonPage : ContentPage
{
    private readonly MoonViewModel _vm;

    public MoonPage(MoonViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _vm.Refresh();
        Root.Opacity = 0;
        await Root.FadeToAsync(1, 220, Easing.CubicOut);
    }
}
