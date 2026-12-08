namespace LunarHome.Controls;

/// <summary>Floating glass navigation bar: Calendar / Moon / Settings. The selected tab is a brighter glass pill.</summary>
public partial class GlassTabBar : GlassCard
{
    private static readonly string[] Routes = { "//calendar", "//moon", "//settings" };

    public static readonly BindableProperty SelectedIndexProperty = BindableProperty.Create(
        nameof(SelectedIndex), typeof(int), typeof(GlassTabBar), 0,
        propertyChanged: (b, _, _) => ((GlassTabBar)b).Refresh());

    public int SelectedIndex
    {
        get => (int)GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    public GlassTabBar()
    {
        InitializeComponent();
        Refresh();
    }

    private void Refresh()
    {
        var tabs = new[] { Tab0, Tab1, Tab2 };
        var labels = new[] { Label0, Label1, Label2 };
        var selectedBrush = (Brush)Application.Current!.Resources["GlassSelectedBrush"];
        var secondary = (Color)Application.Current.Resources["TextSecondary"];
        for (int i = 0; i < 3; i++)
        {
            bool on = i == SelectedIndex;
            tabs[i].Background = on ? selectedBrush : new SolidColorBrush(Colors.Transparent);
            tabs[i].StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(22) };
            labels[i].TextColor = on ? (Color)Application.Current.Resources["MidnightBlue"] : secondary;
        }
    }

    private void OnTab0(object? s, TappedEventArgs e) => Go(0);
    private void OnTab1(object? s, TappedEventArgs e) => Go(1);
    private void OnTab2(object? s, TappedEventArgs e) => Go(2);

    private static async void Go(int index)
    {
        if (Shell.Current is { } shell) await shell.GoToAsync(Routes[index]);
    }
}
