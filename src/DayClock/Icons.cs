using UnityEngine;

namespace DayClock;

/// <summary>Sun and moon sprites drawn once at startup from signed distances, antialiased, white on clear.</summary>
internal static class Icons
{
    private const int Size = 64;

    private static Sprite _sun;
    private static Sprite _moon;

    internal static Sprite Sun => _sun ??= Draw(SunDistance);
    internal static Sprite Moon => _moon ??= Draw(MoonDistance);

    private delegate float Distance(Vector2 p);

    private static Sprite Draw(Distance distance)
    {
        var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
        };
        var pixels = new Color32[Size * Size];
        var centre = new Vector2(Size / 2f, Size / 2f);
        for (var y = 0; y < Size; y++)
        for (var x = 0; x < Size; x++)
        {
            var d = distance(new Vector2(x + 0.5f, y + 0.5f) - centre);
            var alpha = Mathf.Clamp01(0.5f - d);
            pixels[y * Size + x] = new Color32(255, 255, 255, (byte)(alpha * 255));
        }

        texture.SetPixels32(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f));
    }

    // A disc with eight rays around it.
    private static float SunDistance(Vector2 p)
    {
        var d = p.magnitude - 12f;
        for (var i = 0; i < 8; i++)
        {
            var angle = i * Mathf.PI / 4f;
            var dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            d = Mathf.Min(d, Segment(p, dir * 18f, dir * 27f) - 2.6f);
        }

        return d;
    }

    // A disc with an offset disc cut out of it.
    private static float MoonDistance(Vector2 p)
    {
        var outer = p.magnitude - 24f;
        var inner = (p - new Vector2(11f, 8f)).magnitude - 20f;
        return Mathf.Max(outer, -inner);
    }

    private static float Segment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        var t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return (p - (a + ab * t)).magnitude;
    }
}
