using Android.Graphics;
using LunarHome.Core.Services.Rendering;

namespace LunarHome.Platforms.Android.Widgets;

/// <summary>
/// Turns the shared Core moon picture into a Bitmap for RemoteViews (RemoteViews cannot host custom drawing).
/// The widget and the app therefore show exactly the same textured Moon.
/// </summary>
internal static class MoonBitmapRenderer
{
    public static Bitmap Render(double elongationDegrees, int sizePx = 144)
    {
        int[] argb = MoonImageRenderer.RenderArgb(elongationDegrees, sizePx);
        return Bitmap.CreateBitmap(argb, sizePx, sizePx, Bitmap.Config.Argb8888!)!;
    }
}
