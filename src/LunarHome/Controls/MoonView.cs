using System.Collections.Concurrent;
using LunarHome.Core.Services.Rendering;
using Microsoft.Maui.Controls.Shapes;

namespace LunarHome.Controls;

/// <summary>
/// Textured Moon for a given Moon–Sun elongation (0° new … 180° full … 360°), rendered by the shared
/// Core <see cref="MoonImageRenderer"/> (same picture as the home-screen widget). It sits on a small night-sky
/// disc so the pale Moon keeps its contrast on the white glass. Rendered off the UI thread and cached per
/// (elongation rounded to 0.5°, pixel size).
/// </summary>
public class MoonView : Grid
{
    private static readonly ConcurrentDictionary<(int, int), byte[]> Cache = new();
    private readonly Image _image = new() { Aspect = Aspect.AspectFit, IsOpaque = false };
    private int _version;

    public static readonly BindableProperty ElongationProperty = BindableProperty.Create(
        nameof(Elongation), typeof(double), typeof(MoonView), 0.0,
        propertyChanged: (b, _, _) => ((MoonView)b).Reload());

    public static readonly BindableProperty PixelSizeProperty = BindableProperty.Create(
        nameof(PixelSize), typeof(int), typeof(MoonView), 240,
        propertyChanged: (b, _, _) => ((MoonView)b).Reload());

    public double Elongation
    {
        get => (double)GetValue(ElongationProperty);
        set => SetValue(ElongationProperty, value);
    }

    /// <summary>Resolution of the rendered bitmap in pixels (square). Pick ≈ 2–3× the on-screen dp size.</summary>
    public int PixelSize
    {
        get => (int)GetValue(PixelSizeProperty);
        set => SetValue(PixelSizeProperty, value);
    }

    public static readonly BindableProperty ShowBackdropProperty = BindableProperty.Create(
        nameof(ShowBackdrop), typeof(bool), typeof(MoonView), true,
        propertyChanged: (b, _, n) => ((MoonView)b)._sky.IsVisible = (bool)n);

    /// <summary>Whether the dark night-sky disc (and its outline) is drawn behind the Moon. False = Moon only, no border.</summary>
    public bool ShowBackdrop
    {
        get => (bool)GetValue(ShowBackdropProperty);
        set => SetValue(ShowBackdropProperty, value);
    }

    private readonly Ellipse _sky;

    public MoonView()
    {
        var sky = _sky = new Ellipse
        {
            Scale = 0.93,
            Fill = new RadialGradientBrush(new GradientStopCollection
            {
                new GradientStop(Color.FromArgb("#2B2B2B"), 0f),
                new GradientStop(Color.FromArgb("#141414"), 0.7f),
                new GradientStop(Color.FromArgb("#050505"), 1f),
            }, new Point(0.4, 0.35), 0.75),
            Stroke = new SolidColorBrush(Color.FromArgb("#59FFFFFF")),
            StrokeThickness = 1,
        };
        Children.Add(sky);
        Children.Add(_image);
    }

    private void Reload()
    {
        int version = ++_version;
        int size = Math.Clamp(PixelSize, 48, 800);
        int key = (int)Math.Round(((Elongation % 360 + 360) % 360) * 2);
        double elong = key / 2.0;

        if (Cache.TryGetValue((key, size), out var cached))
        {
            _image.Source = ImageSource.FromStream(() => new MemoryStream(cached));
            return;
        }

        Task.Run(() =>
        {
            var png = Cache.GetOrAdd((key, size), _ => MoonImageRenderer.RenderPng(elong, size));
            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (version == _version)
                    _image.Source = ImageSource.FromStream(() => new MemoryStream(png));
            });
        });
    }
}
