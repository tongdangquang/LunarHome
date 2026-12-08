using LunarHome.ViewModels;

namespace LunarHome.Views;

public partial class DayDetailPage : ContentPage
{
    public DayDetailPage(DayDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        Root.Opacity = 0;
        await Root.FadeToAsync(1, 220, Easing.CubicOut);
    }
}
