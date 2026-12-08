using LunarHome.Core.Services.Rendering;
using Xunit;

namespace LunarHome.Tests;

public class MoonImageTests
{
    private static double Luma(int argb)
    {
        int a = argb >>> 24, r = (argb >> 16) & 255, g = (argb >> 8) & 255, b = argb & 255;
        return a / 255.0 * (0.299 * r + 0.587 * g + 0.114 * b);
    }

    private static double HalfMean(int[] px, int size, bool right)
    {
        double sum = 0; int n = 0;
        for (int y = size / 4; y < size * 3 / 4; y++)
            for (int x = right ? size / 2 + 4 : size / 8; x < (right ? size * 7 / 8 : size / 2 - 4); x++)
            { sum += Luma(px[y * size + x]); n++; }
        return sum / n;
    }

    [Fact]
    public void Argb_has_requested_dimensions_and_transparent_corners()
    {
        var px = MoonImageRenderer.RenderArgb(120, 96);
        Assert.Equal(96 * 96, px.Length);
        Assert.Equal(0, px[0] >>> 24);
    }

    [Fact]
    public void Full_moon_is_much_brighter_than_new_moon()
    {
        int size = 128;
        double full = HalfMean(MoonImageRenderer.RenderArgb(180, size), size, true);
        double dark = HalfMean(MoonImageRenderer.RenderArgb(0, size), size, true);
        Assert.True(full > dark * 4, $"full {full:F1} vs new {dark:F1}");
    }

    [Fact]
    public void Waxing_quarter_is_lit_on_the_right_and_waning_on_the_left()
    {
        int size = 128;
        var first = MoonImageRenderer.RenderArgb(90, size);
        Assert.True(HalfMean(first, size, true) > HalfMean(first, size, false) * 3);
        var last = MoonImageRenderer.RenderArgb(270, size);
        Assert.True(HalfMean(last, size, false) > HalfMean(last, size, true) * 3);
    }

    [Fact]
    public void Surface_has_visible_texture_not_a_flat_disc()
    {
        int size = 160;
        var px = MoonImageRenderer.RenderArgb(180, size);
        var values = new List<double>();
        for (int y = size / 3; y < size * 2 / 3; y++)
            for (int x = size / 3; x < size * 2 / 3; x++) values.Add(Luma(px[y * size + x]));
        double mean = values.Average();
        double sd = Math.Sqrt(values.Average(v => (v - mean) * (v - mean)));
        Assert.True(sd > 8, $"std dev {sd:F1}");
    }

    [Fact]
    public void Png_has_valid_signature_and_ihdr()
    {
        var png = MoonImageRenderer.RenderPng(90, 64);
        Assert.Equal(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }, png[..8]);
        Assert.Equal("IHDR", System.Text.Encoding.ASCII.GetString(png, 12, 4));
        Assert.Equal(64, (png[16] << 24) | (png[17] << 16) | (png[18] << 8) | png[19]);
        Assert.Equal("IEND", System.Text.Encoding.ASCII.GetString(png, png.Length - 8, 4));
    }

    [Fact]
    public void Rendering_is_deterministic()
    {
        Assert.Equal(MoonImageRenderer.RenderArgb(100, 64), MoonImageRenderer.RenderArgb(100, 64));
    }
}
