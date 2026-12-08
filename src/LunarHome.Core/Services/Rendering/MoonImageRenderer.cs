namespace LunarHome.Core.Services.Rendering;

/// <summary>
/// Renders a textured Moon (maria, craters, Tycho's rays) lit for a given Moon–Sun elongation.
/// Pure math → ARGB pixels, so the MAUI app and the Android widget share exactly the same picture.
///
/// Orientation: naked-eye view from the northern hemisphere (north up, Mare Crisium upper right,
/// waxing Moon lit on the right). Surface features use approximate selenographic positions of the
/// principal maria and craters; fine detail is procedural noise. This is an illustration, not an atlas.
/// Shading: Lommel–Seeliger law (I = μ0 / (μ0 + μ)), which keeps the full Moon flat like the real one.
/// </summary>
public static class MoonImageRenderer
{
    private const double DiscFraction = 0.84;   // moon radius relative to half the image (rest = soft glow)
    private const double Earthshine = 0.075;
    private static readonly object Gate = new();
    private static readonly Dictionary<int, SurfaceMap> Surfaces = new();

    // ---- feature tables (selenographic degrees: +lat north, +lon east) ----
    private readonly record struct Mare(double Lat, double Lon, double RLat, double RLon, double Strength);

    private static readonly Mare[] Maria =
    {
        new(34, -17, 19, 22, 0.92),   // Imbrium
        new(14, -52, 28, 36, 0.78),   // Oceanus Procellarum
        new(28, 17.5, 11, 11, 0.92),  // Serenitatis
        new(8.5, 31, 10, 15, 0.90),   // Tranquillitatis
        new(17, 59, 8, 7, 0.95),      // Crisium
        new(-8, 51, 10, 8, 0.85),     // Fecunditatis
        new(-15, 35, 5.5, 5.5, 0.85), // Nectaris
        new(-21, -16, 11, 12, 0.80),  // Nubium
        new(-24, -39, 6.5, 6.5, 0.92),// Humorum
        new(7.5, -31, 11, 13, 0.80),  // Insularum
        new(-10, -23, 6, 6, 0.75),    // Cognitum
        new(13, 4, 5, 5.5, 0.85),     // Vaporum
        new(0, 0, 4, 5, 0.60),        // Sinus Medii
        new(59, -5, 6, 30, 0.62),      // Frigoris
        new(-5, -68, 5, 5, 0.85),     // Grimaldi basin
    };

    private readonly record struct Crater(double Lat, double Lon, double Radius, double Brightness, bool DarkFloor);

    private static readonly Crater[] NamedCraters =
    {
        new(-43.3, -11.4, 2.3, 0.34, false),  // Tycho
        new(9.7, -20, 2.0, 0.26, false),      // Copernicus
        new(8.1, -38, 1.4, 0.24, false),      // Kepler
        new(23.7, -47.4, 1.3, 0.34, false),   // Aristarchus
        new(-8.9, 61, 2.2, 0.20, false),      // Langrenus
        new(51.6, -9.3, 2.3, 0.0, true),      // Plato
    };

    private sealed class SurfaceMap
    {
        public required float[] Albedo;
        public required float[] Mare;
    }

    // ------------------------------------------------------------------ public API

    /// <summary>Non-premultiplied ARGB pixels (row-major, <paramref name="size"/>×size).</summary>
    public static int[] RenderArgb(double elongationDeg, int size)
    {
        var surface = GetSurface(size);
        var pixels = new int[size * size];
        double e = elongationDeg * Math.PI / 180.0;
        // Sun direction in the view frame: new → behind the Moon, first quarter → right, full → toward viewer.
        double lx = Math.Sin(e), lz = -Math.Cos(e);
        double illum = (1 - Math.Cos(e)) / 2.0;
        double c = size / 2.0, radius = c * DiscFraction;
        double glowReach = 0.20;

        for (int py = 0; py < size; py++)
        {
            for (int px = 0; px < size; px++)
            {
                double x = (px + 0.5 - c) / radius;
                double y = (c - (py + 0.5)) / radius;
                double r = Math.Sqrt(x * x + y * y);

                // soft outer glow (brighter when the Moon is more illuminated)
                double glowA = 0;
                if (r > 0.97 && r < 1 + glowReach)
                {
                    double t = Math.Clamp((r - 1) / glowReach, 0, 1);
                    glowA = (1 - t) * (1 - t) * (0.06 + 0.20 * illum);
                }

                double discA = Math.Clamp((1 - r) * radius + 0.5, 0, 1);
                if (discA <= 0)
                {
                    if (glowA > 0.002) pixels[py * size + px] = Pack(glowA, 205, 228, 255);
                    continue;
                }

                double nz = Math.Sqrt(Math.Max(0, 1 - r * r));
                double nl = x * lx + nz * lz;                    // μ0
                double shade = nl > 0 ? 2.0 * nl / (nl + nz + 1e-6) : 0;   // Lommel–Seeliger, full moon ≈ 1
                shade = Math.Min(1.0, shade);

                int idx = py * size + px;
                double albedo = surface.Albedo[idx];
                double mare = surface.Mare[idx];
                double limb = 0.88 + 0.12 * nz;

                double lit = albedo * shade * limb * 1.28;
                double dark = albedo * Earthshine;
                double v = Math.Min(1.0, lit + dark * (1 - shade));

                // subtle colour: maria slightly cooler, highlands slightly warmer; earthshine bluish
                double rC = v * (0.98 - 0.05 * mare) + (1 - shade) * 0.006;
                double gC = v * (0.985 - 0.02 * mare) + (1 - shade) * 0.012;
                double bC = v * (1.0) + (1 - shade) * 0.03;
                int R = ToByte(rC), G = ToByte(gC), B = ToByte(bC);

                double outA = discA + glowA * (1 - discA);
                if (discA < 1 && glowA > 0)
                {
                    double gw = glowA * (1 - discA);
                    R = (int)((R * discA + 205 * gw) / outA);
                    G = (int)((G * discA + 228 * gw) / outA);
                    B = (int)((B * discA + 255 * gw) / outA);
                }
                pixels[idx] = Pack(outA, R, G, B);
            }
        }
        return pixels;
    }

    public static byte[] RenderPng(double elongationDeg, int size)
        => PngEncoder.Encode(RenderArgb(elongationDeg, size), size, size);

    // ------------------------------------------------------------------ surface (phase independent)

    private static SurfaceMap GetSurface(int size)
    {
        lock (Gate)
        {
            if (!Surfaces.TryGetValue(size, out var map))
                Surfaces[size] = map = BuildSurface(size);
            return map;
        }
    }

    private static SurfaceMap BuildSurface(int size)
    {
        var albedo = new float[size * size];
        var mareMap = new float[size * size];
        double c = size / 2.0, radius = c * DiscFraction;

        // deterministic scatter of small craters
        var rnd = new Lcg(20260812);
        const int CraterCount = 150;
        var cx = new double[CraterCount]; var cy = new double[CraterCount]; var cz = new double[CraterCount];
        var cr = new double[CraterCount]; var cosThr = new double[CraterCount];
        for (int i = 0; i < CraterCount; i++)
        {
            double lat = Math.Asin(2 * rnd.Next() - 1), lon = (rnd.Next() * 2 - 1) * Math.PI;
            cx[i] = Math.Cos(lat) * Math.Sin(lon); cy[i] = Math.Sin(lat); cz[i] = Math.Cos(lat) * Math.Cos(lon);
            double u = rnd.Next();
            cr[i] = 0.55 + 3.2 * u * u * u;                       // degrees; many small, few large
            cosThr[i] = Math.Cos(Math.Min(60, cr[i] * 1.35) * Math.PI / 180.0);
        }

        for (int py = 0; py < size; py++)
        {
            for (int px = 0; px < size; px++)
            {
                double x = (px + 0.5 - c) / radius;
                double y = (c - (py + 0.5)) / radius;
                double r2 = x * x + y * y;
                if (r2 > 1.03) continue;
                double nz = Math.Sqrt(Math.Max(0, 1 - r2));
                double ny = Math.Clamp(y, -1, 1);
                double lat = Math.Asin(ny) * 180 / Math.PI;
                double lon = Math.Atan2(x, nz) * 180 / Math.PI;

                // highlands: mid-grey with large-scale mottling
                double n = Fbm(x * 2.6 + 11, y * 2.6 + 5, nz * 2.6 + 3);
                double value = 0.62 + (n - 0.5) * 0.30;

                // maria: ragged ellipses, noticeably darker
                double mareW = 0;
                double edgeNoise = Fbm(x * 3.4 + 40, y * 3.4 + 20, nz * 3.4 + 7) - 0.5;
                foreach (var m in Maria)
                {
                    double dLat = (lat - m.Lat) / m.RLat;
                    double dLon = (lon - m.Lon) * Math.Cos(m.Lat * Math.PI / 180) / m.RLon;
                    double d = Math.Sqrt(dLat * dLat + dLon * dLon) + edgeNoise * 0.85;
                    double w = SmoothStep(1.12, 0.5, d) * m.Strength;
                    if (w > mareW) mareW = w;
                }
                double mareTone = 0.33 + 0.08 * Fbm(x * 6 + 3, y * 6 + 9, nz * 6 + 1);
                value += (mareTone - value) * mareW;

                // Tycho's rays
                {
                    double dLat = lat - (-43.3), dLon = (lon - (-11.4)) * Math.Cos(-43.3 * Math.PI / 180);
                    double dist = Math.Sqrt(dLat * dLat + dLon * dLon);
                    if (dist > 2.5 && dist < 48)
                    {
                        double ang = Math.Atan2(dLat, dLon);
                        double ray = RayPattern(ang);
                        value += 0.20 * ray * (1 - dist / 48) * (1 - mareW * 0.6);
                    }
                }

                // named craters
                foreach (var cra in NamedCraters)
                {
                    double ang = AngularDistance(lat, lon, cra.Lat, cra.Lon);
                    double t = ang / cra.Radius;
                    if (t < 1.4)
                    {
                        if (cra.DarkFloor) { if (t < 1) value -= 0.14 * (1 - t * 0.5); }
                        else if (t < 1) value += cra.Brightness * (1 - t * 0.35);
                        value += 0.04 * Math.Exp(-Math.Pow((t - 1) / 0.3, 2));
                    }
                }

                // procedural small craters (bowl + bright rim)
                double px3 = x, py3 = ny, pz3 = nz;
                // pixel vector uses (east, north, toward viewer)
                double vx = px3, vy = py3, vz = pz3;
                for (int i = 0; i < CraterCount; i++)
                {
                    double dot = vx * cx[i] + vy * cy[i] + vz * cz[i];
                    if (dot < cosThr[i]) continue;
                    double t = Math.Acos(Math.Min(1, dot)) * 180 / Math.PI / cr[i];
                    if (t < 0.9) value *= 0.985;
                    value += 0.03 * Math.Exp(-Math.Pow((t - 1) / 0.3, 2));
                }

                // fine grain
                value += (Hash((int)(px * 1.0), py, 17) - 0.5) * 0.03;

                int idx = py * size + px;
                albedo[idx] = (float)Math.Clamp(value, 0.12, 0.92);
                mareMap[idx] = (float)Math.Clamp(mareW, 0, 1);
            }
        }
        return new SurfaceMap { Albedo = albedo, Mare = mareMap };
    }

    // ------------------------------------------------------------------ math helpers

    private static double AngularDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double d2r = Math.PI / 180;
        double a1 = lat1 * d2r, a2 = lat2 * d2r;
        double cos = Math.Sin(a1) * Math.Sin(a2) + Math.Cos(a1) * Math.Cos(a2) * Math.Cos((lon1 - lon2) * d2r);
        return Math.Acos(Math.Clamp(cos, -1, 1)) / d2r;
    }

    private static double RayPattern(double angle)
    {
        const int Rays = 40;
        double u = (angle + Math.PI) / (2 * Math.PI) * Rays;
        int i = (int)Math.Floor(u);
        double f = u - i;
        double a = Hash(i % Rays, 3, 9), b = Hash((i + 1) % Rays, 3, 9);
        double h = a + (b - a) * (f * f * (3 - 2 * f));
        return Math.Max(0, (h - 0.55) / 0.45);
    }

    private static double SmoothStep(double edge0, double edge1, double x)
    {
        double t = Math.Clamp((x - edge0) / (edge1 - edge0), 0, 1);
        return t * t * (3 - 2 * t);
    }

    private static float Hash(int x, int y, int z)
    {
        unchecked
        {
            uint h = (uint)x * 374761393u + (uint)y * 668265263u + (uint)z * 2246822519u + 1013904223u;
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            return (h & 0xFFFFFF) / (float)0x1000000;
        }
    }

    private static double ValueNoise(double x, double y, double z)
    {
        int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y), iz = (int)Math.Floor(z);
        double fx = x - ix, fy = y - iy, fz = z - iz;
        fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy); fz = fz * fz * (3 - 2 * fz);
        double Lerp(double a, double b, double t) => a + (b - a) * t;
        double x00 = Lerp(Hash(ix, iy, iz), Hash(ix + 1, iy, iz), fx);
        double x10 = Lerp(Hash(ix, iy + 1, iz), Hash(ix + 1, iy + 1, iz), fx);
        double x01 = Lerp(Hash(ix, iy, iz + 1), Hash(ix + 1, iy, iz + 1), fx);
        double x11 = Lerp(Hash(ix, iy + 1, iz + 1), Hash(ix + 1, iy + 1, iz + 1), fx);
        return Lerp(Lerp(x00, x10, fy), Lerp(x01, x11, fy), fz);
    }

    private static double Fbm(double x, double y, double z)
    {
        double sum = 0, amp = 0.5, norm = 0;
        for (int o = 0; o < 4; o++)
        {
            sum += amp * ValueNoise(x, y, z);
            norm += amp;
            x *= 2.03; y *= 2.03; z *= 2.03; amp *= 0.5;
        }
        return sum / norm;
    }

    private static int ToByte(double v) => (int)Math.Clamp(v * 255.0 + 0.5, 0, 255);

    private static int Pack(double a, int r, int g, int b)
        => (ToByte(a) << 24) | (Math.Clamp(r, 0, 255) << 16) | (Math.Clamp(g, 0, 255) << 8) | Math.Clamp(b, 0, 255);

    private sealed class Lcg
    {
        private uint _s;
        public Lcg(uint seed) => _s = seed;
        public double Next()
        {
            _s = unchecked(_s * 1664525u + 1013904223u);
            return (_s >> 8) / (double)(1 << 24);
        }
    }
}
