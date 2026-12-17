using System;
using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// Paints the Level Complete celebration's pictures in code: the gold star, its empty
    /// socket, the sparkle, the sunburst, the glow and the ribbon. They are copies of the shapes
    /// designed in Rive (Rive/win_stars.rml): same sizes, same colours, same gradients.
    ///
    /// How: the same trick as GemSpriteFactory. For every pixel we ask a SIGNED DISTANCE
    /// FUNCTION how far the pixel is from a shape's edge (negative = inside), then:
    ///   fill    = colour where the distance is below 0
    ///   outline = colour where the distance is close to 0 (|distance| < half the thickness)
    /// Layers are painted back to front and blended with "alpha over", like a stack of
    /// see-through sheets. Sizes are in Rive's units (the artboard is 720 x 640) and Rive's
    /// direction: y grows DOWNWARDS, angles are in radians and turn clockwise.
    ///
    /// Each picture is painted once, when the game starts, and kept (about 3 MB of textures).
    /// </summary>
    public static class CelebrationArt
    {
        // Rive colours are written ARGB: 0xAARRGGBB.
        static Color Argb(uint argb) => new Color(
            ((argb >> 16) & 0xFF) / 255f, ((argb >> 8) & 0xFF) / 255f, (argb & 0xFF) / 255f, ((argb >> 24) & 0xFF) / 255f);

        static Sprite star, socket, sparkle, sunburst, glow, ribbon;

        /// <summary>Size of the star picture, in Rive units (the big middle star plus its outline).</summary>
        public const float StarArtSize = 210f;
        /// <summary>Size of the socket picture, in Rive units.</summary>
        public const float SocketArtSize = 216f;
        public static readonly Vector2 RibbonArtSize = new Vector2(684f, 144f);

        // ------------------------------------------------------------------ the pictures

        /// <summary>
        /// The gold star (Rive "Star 2": 196 wide). Back to front: gold body with a brown
        /// outline, a lighter bevel, a white shine. The small stars use the same picture, shrunk.
        /// </summary>
        public static Sprite Star => Cached(ref star, () => Paint(new Vector2(StarArtSize, StarArtSize), 1.5f, p =>
        {
            float body = RoundedStar(p, 5, 98f, 0.5f, 13f);
            Color c = Clear;
            c = Over(c, Fill(body, LinearY(p.y, -98f, 98f, 0xFFFFF27A, 0.55f, 0xFFFFC21C, 0xFFFF8A00)));
            c = Over(c, Stroke(body, 11f, Argb(0xFF9A4A00)));
            c = Over(c, Fill(RoundedStar(p - new Vector2(0f, 5f), 5, 60f, 0.5f, 8f), Argb(0x66FFF6B0)));
            c = Over(c, Fill(Ellipse(Rotate(p - new Vector2(-24f, -32f), -0.6f), 26f, 12f), Argb(0xB3FFFFFF)));
            return c;
        }));

        /// <summary>The empty slot a star lands in: a dark star with a lilac rim (Rive "Socket 2").</summary>
        public static Sprite Socket => Cached(ref socket, () => Paint(new Vector2(SocketArtSize, SocketArtSize), 1.5f, p =>
        {
            float d = RoundedStar(p, 5, 104f, 0.5f, 14f);
            return Over(Fill(d, Argb(0xD92A1145)), Stroke(d, 7f, Argb(0xFF8F6BC9)));
        }));

        /// <summary>A white four-point twinkle, tinted per sparkle (Rive "Spark", 40 wide).</summary>
        public static Sprite Sparkle => Cached(ref sparkle, () => Paint(new Vector2(40f, 40f), 3f, p =>
            Fill(StarPolygon(p, 4, 20f, 0.3f), Color.white)));

        /// <summary>
        /// The sunburst: one 16-point star with very thin points reads as rays of light. A radial
        /// gradient fades it to nothing at 306 units from the middle.
        /// </summary>
        public static Sprite Sunburst => Cached(ref sunburst, () => Paint(new Vector2(640f, 640f), 0.8f, p =>
            Fill(StarPolygon(p, 16, 320f, 0.12f), Radial(p.magnitude, 306f, 0xA6FFE27A, 0x00FFE27A))));

        /// <summary>The soft warm glow behind the stars (drawn squashed to 75% height).</summary>
        public static Sprite Glow => Cached(ref glow, () => Paint(new Vector2(560f, 560f), 0.25f, p =>
            Fill(p.magnitude - 280f, Radial(p.magnitude, 280f, 0xB3FFF0B8, 0x00FFD24A))));

        /// <summary>
        /// The purple ribbon band with gold trim and two notched tails. The title text is a
        /// separate Text on top, so it can change ("LEVEL 12 COMPLETE!").
        /// </summary>
        public static Sprite Ribbon => Cached(ref ribbon, () => Paint(RibbonArtSize, 1.5f, p =>
        {
            Color c = Clear;
            // Tails first: they sit behind the band. Points copied from the Rive file.
            Vector2[] left = { new Vector2(-336f, -12f), new Vector2(-236f, -12f), new Vector2(-236f, 64f), new Vector2(-336f, 64f), new Vector2(-308f, 26f) };
            Vector2[] right = { new Vector2(236f, -12f), new Vector2(336f, -12f), new Vector2(308f, 26f), new Vector2(336f, 64f), new Vector2(236f, 64f) };
            foreach (Vector2[] tail in new[] { right, left })
            {
                float d = Polygon(p, tail);
                c = Over(c, Fill(d, Argb(0xFF4A1593)));
                c = Over(c, Stroke(d, 6f, Argb(0xFFE0A92E)));
            }
            float band = RoundedBox(p, new Vector2(270f, 50f), 26f);
            c = Over(c, Fill(band, LinearY(p.y, -50f, 50f, 0xFFB46BFF, 0.5f, 0xFF8F45E4, 0xFF6A22C9)));
            c = Over(c, Stroke(band, 7f, Argb(0xFFFFC83D)));
            c = Over(c, Fill(RoundedBox(p - new Vector2(0f, -24f), new Vector2(240f, 11f), 11f), Argb(0x40FFFFFF)));
            return c;
        }));

        static Sprite Cached(ref Sprite sprite, Func<Sprite> paint)
        {
            if (sprite == null) // also true if Unity destroyed it between Play sessions
                sprite = paint();
            return sprite;
        }

        // ------------------------------------------------------------------ painting

        static readonly Color Clear = new Color(0f, 0f, 0f, 0f);

        /// <summary>
        /// Paints a picture "size" Rive units big at "pixelsPerUnit" detail. shade(p) returns the
        /// colour at point p, measured from the picture's centre with y pointing DOWN (Rive's way).
        /// </summary>
        static Sprite Paint(Vector2 size, float pixelsPerUnit, Func<Vector2, Color> shade)
        {
            int width = Mathf.CeilToInt(size.x * pixelsPerUnit);
            int height = Mathf.CeilToInt(size.y * pixelsPerUnit);
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            pixelSize = 1f / pixelsPerUnit;
            var pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    // Texture rows go UP from the bottom; Rive's y goes DOWN, hence the flip.
                    var p = new Vector2((x + 0.5f) * pixelSize - size.x / 2f, size.y / 2f - (y + 0.5f) * pixelSize);
                    pixels[y * width + x] = shade(p);
                }
            }
            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), pixelsPerUnit);
        }

        static float pixelSize = 1f; // one pixel in Rive units, for the smooth edges

        /// <summary>How much of a pixel is inside a shape: 1 inside, 0 outside, a one-pixel fade on the edge.</summary>
        static float Coverage(float distance) => Mathf.Clamp01(0.5f - distance / pixelSize);

        static Color Fill(float distance, Color color)
        {
            color.a *= Coverage(distance);
            return color;
        }

        /// <summary>An outline centred on the edge, like Rive's strokes: half inside, half outside.</summary>
        static Color Stroke(float distance, float thickness, Color color)
        {
            color.a *= Coverage(Mathf.Abs(distance) - thickness / 2f);
            return color;
        }

        /// <summary>"Alpha over": lay a see-through colour on top of another.</summary>
        static Color Over(Color below, Color above)
        {
            float a = above.a + below.a * (1f - above.a);
            if (a <= 0f)
                return Clear;
            Color rgb = (above * above.a + below * below.a * (1f - above.a)) / a;
            rgb.a = a;
            return rgb;
        }

        /// <summary>A vertical three-stop gradient from "top" (at y = from) to "bottom" (at y = to).</summary>
        static Color LinearY(float y, float from, float to, uint top, float middleAt, uint middle, uint bottom)
        {
            float t = Mathf.InverseLerp(from, to, y);
            return t < middleAt
                ? Color.Lerp(Argb(top), Argb(middle), t / middleAt)
                : Color.Lerp(Argb(middle), Argb(bottom), (t - middleAt) / (1f - middleAt));
        }

        /// <summary>A two-stop radial gradient: "inner" at the centre, "outer" at "radius" and beyond.</summary>
        static Color Radial(float distanceFromCentre, float radius, uint inner, uint outer) =>
            Color.Lerp(Argb(inner), Argb(outer), distanceFromCentre / radius);

        // ------------------------------------------------------------------ shapes (signed distances)

        /// <summary>Turns a point the opposite way to "angle", which turns the SHAPE by "angle".</summary>
        static Vector2 Rotate(Vector2 p, float angle)
        {
            float cos = Mathf.Cos(angle), sin = Mathf.Sin(angle);
            return new Vector2(cos * p.x + sin * p.y, -sin * p.x + cos * p.y);
        }

        /// <summary>
        /// A star like Rive's: "points" tips on a circle of "radius", the dents at radius x
        /// innerRatio, first tip pointing straight up.
        /// </summary>
        static float StarPolygon(Vector2 p, int points, float radius, float innerRatio)
        {
            var corners = new Vector2[points * 2];
            for (int i = 0; i < corners.Length; i++)
            {
                float angle = -Mathf.PI / 2f + i * Mathf.PI / points; // -90° = up, because y points down
                float r = i % 2 == 0 ? radius : radius * innerRatio;
                corners[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * r;
            }
            return Polygon(p, corners);
        }

        /// <summary>
        /// A star with rounded corners: a slightly smaller star, "inflated" by the corner radius.
        /// Subtracting a number from a distance grows the shape and rounds every corner.
        /// </summary>
        static float RoundedStar(Vector2 p, int points, float radius, float innerRatio, float cornerRadius) =>
            StarPolygon(p, points, radius - cornerRadius, innerRatio) - cornerRadius;

        /// <summary>A box of half-size "half" with rounded corners, centred on 0.</summary>
        static float RoundedBox(Vector2 p, Vector2 half, float radius)
        {
            radius = Mathf.Min(radius, Mathf.Min(half.x, half.y));
            Vector2 q = new Vector2(Mathf.Abs(p.x), Mathf.Abs(p.y)) - half + new Vector2(radius, radius);
            return Vector2.Max(q, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - radius;
        }

        /// <summary>An ellipse with radii a and b (an approximation, plenty for soft shapes).</summary>
        static float Ellipse(Vector2 p, float a, float b) =>
            (new Vector2(p.x / a, p.y / b).magnitude - 1f) * Mathf.Min(a, b);

        /// <summary>
        /// Distance to any closed polygon (Inigo Quilez's method): the nearest edge gives the
        /// distance, and counting how many edges a sideways ray crosses tells inside from outside.
        /// </summary>
        static float Polygon(Vector2 p, Vector2[] v)
        {
            float best = Vector2.Dot(p - v[0], p - v[0]);
            float sign = 1f;
            for (int i = 0, j = v.Length - 1; i < v.Length; j = i, i++)
            {
                Vector2 edge = v[j] - v[i];
                Vector2 w = p - v[i];
                Vector2 nearest = w - edge * Mathf.Clamp01(Vector2.Dot(w, edge) / Vector2.Dot(edge, edge));
                best = Mathf.Min(best, Vector2.Dot(nearest, nearest));

                bool above = p.y >= v[i].y, below = p.y < v[j].y, left = edge.x * w.y > edge.y * w.x;
                if ((above && below && left) || (!above && !below && !left))
                    sign = -sign;
            }
            return sign * Mathf.Sqrt(best);
        }
    }
}
