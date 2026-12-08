using Microsoft.Maui.Controls.Shapes;

namespace LunarHome.Controls;

/// <summary>
/// Floating frosted-glass surface: translucent white gradient body, luminous gradient border and a soft cool shadow
/// (the shadow is what lifts the white glass off the white page).
/// Tokens come from Colors.xaml (GlassFillBrush / GlassStrokeBrush / GlassShadow).
/// </summary>
public class GlassCard : Border
{
    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(double), typeof(GlassCard), 28.0,
        propertyChanged: (b, _, n) => ((GlassCard)b).ApplyShape((double)n));

    public double CornerRadius
    {
        get => (double)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    public GlassCard()
    {
        StrokeThickness = 1;
        Padding = new Thickness(18);
        this.SetDynamicResource(BackgroundProperty, "GlassFillBrush");
        this.SetDynamicResource(StrokeProperty, "GlassStrokeBrush");
        Shadow = new Shadow
        {
            Brush = new SolidColorBrush(Color.FromArgb("#3A3F6FA0")),
            Offset = new Point(0, 6),
            Radius = 18,
            Opacity = 0.55f,
        };
        ApplyShape(CornerRadius);
    }

    private void ApplyShape(double r) => StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(r) };
}
