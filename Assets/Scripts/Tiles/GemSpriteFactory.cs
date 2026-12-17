using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// Draws all of the game's graphics with code, so the prototype needs no art files.
    ///
    /// Each gem has its own colour AND its own shape (square, circle, diamond, star,
    /// hexagon), which also helps colour-blind players.
    ///
    /// The shapes are drawn with "signed distance functions" (SDFs): for every pixel we
    /// calculate how far it is from the edge of the shape (negative = inside). That makes
    /// smooth, anti-aliased edges and outlines easy.
    ///
    /// All five gems are packed side by side into ONE texture, a "sprite atlas", and each gem
    /// sprite is just a rectangle of it. Why? Every board gem then uses the same texture, so
    /// the GPU can draw the whole board in one batch. It also avoids a Unity 6.7 editor bug:
    /// sprites that use a SpriteMask and DIFFERENT textures were all drawn with one texture
    /// (a board of only green gems). With a shared texture there's nothing to mix up.
    ///
    /// LATER: when you have real artwork, replace GetGemSprite() so it returns your sprites
    /// (pack them with a Unity Sprite Atlas asset for the same reasons).
    /// </summary>
    public static class GemSpriteFactory
    {
        const int GemTextureSize = 128;
        // Empty pixels around each gem in the atlas, so smooth (bilinear) filtering never
        // blends a neighbour's edge into a gem.
        const int AtlasPadding = 2;

        static Sprite[] gemSprites; // indexed by (int)GemType
        static Sprite roundedSquare;
        static Sprite shard;

        /// <summary>Returns the sprite for a gem type (the atlas is built on first use).</summary>
        public static Sprite GetGemSprite(GemType type)
        {
            // "== null" is also true if Unity destroyed the texture, e.g. between Play sessions.
            if (gemSprites == null || gemSprites[0] == null)
                gemSprites = CreateGemAtlas();
            return gemSprites[(int)type];
        }

        /// <summary>
        /// A white rounded square that supports 9-slicing, so it can be stretched to any
        /// size without distorting its corners. Used for board cells and UI panels.
        /// </summary>
        public static Sprite RoundedSquare
        {
            get
            {
                if (roundedSquare == null)
                    roundedSquare = CreateRoundedSquare(64, 16);
                return roundedSquare;
            }
        }

        /// <summary>
        /// A small white triangle used for the shards a gem breaks into. It's white so each
        /// shard can be tinted to its gem's colour with SpriteRenderer.color.
        /// </summary>
        public static Sprite Shard
        {
            get
            {
                if (shard == null)
                    shard = CreateShard(32);
                return shard;
            }
        }

        /// <summary>A soft vertical gradient used for the background.</summary>
        public static Sprite CreateVerticalGradient(Color bottom, Color top)
        {
            const int height = 64;
            var texture = new Texture2D(1, height, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            for (int y = 0; y < height; y++)
                texture.SetPixel(0, y, Color.Lerp(bottom, top, y / (height - 1f)));
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, 1, height), new Vector2(0.5f, 0.5f), height);
        }

        // ------------------------------------------------------------------ gems

        /// <summary>
        /// Draws every gem into one wide texture (the atlas) and cuts one sprite out of it per
        /// gem type:  [ pad | Ruby | pad ][ pad | Sapphire | pad ] ... one cell per gem.
        /// </summary>
        static Sprite[] CreateGemAtlas()
        {
            int size = GemTextureSize;
            int cell = size + AtlasPadding * 2;
            var texture = new Texture2D(cell * GemTypes.Count, cell, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            var atlasPixels = new Color[texture.width * texture.height]; // starts fully transparent
            var sprites = new Sprite[GemTypes.Count];

            for (int i = 0; i < GemTypes.Count; i++)
            {
                Color[] gem = DrawGem((GemType)i);
                int left = i * cell + AtlasPadding;

                // Copy the gem's pixels into its cell of the atlas, row by row.
                for (int y = 0; y < size; y++)
                    System.Array.Copy(gem, y * size, atlasPixels, (y + AtlasPadding) * texture.width + left, size);

                // The sprite is just the gem's rectangle of the shared texture. Same pivot
                // (centre) and pixels-per-unit as before, so a gem is still 1 world unit wide.
                var rect = new Rect(left, AtlasPadding, size, size);
                sprites[i] = Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), size);
            }

            texture.SetPixels(atlasPixels);
            texture.Apply();
            return sprites;
        }

        /// <summary>Draws one gem into a size x size block of pixels.</summary>
        static Color[] DrawGem(GemType type)
        {
            int size = GemTextureSize;

            Color baseColor = GemTypes.GetColor(type);
            Color light = Color.Lerp(baseColor, Color.white, 0.35f);
            Color dark = Color.Lerp(baseColor, Color.black, 0.40f);
            Color outline = Color.Lerp(baseColor, Color.black, 0.60f);

            float pixelSize = 2f / size; // the texture covers -1..1 in "shape space"
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    // Position of this pixel in shape space (-1..1 on both axes).
                    var p = new Vector2((x + 0.5f) / size * 2f - 1f, (y + 0.5f) / size * 2f - 1f);
                    float distance = ShapeDistance(type, p);

                    // Anti-aliased edge: fully opaque inside, fades over one pixel at the edge.
                    float alpha = Mathf.Clamp01(0.5f - distance / pixelSize);
                    if (alpha <= 0f)
                    {
                        pixels[y * size + x] = Color.clear;
                        continue;
                    }

                    // Base shading: lighter at the top, darker at the bottom.
                    Color c = Color.Lerp(dark, light, Mathf.Clamp01(p.y * 0.5f + 0.5f));

                    // A subtle "cut facet" so it looks more like a gem.
                    if (p.x + p.y < 0f)
                        c = Color.Lerp(c, dark, 0.15f);

                    // Dark outline near the edge.
                    float rim = Mathf.InverseLerp(-0.12f, -0.04f, distance);
                    c = Color.Lerp(c, outline, rim);

                    // Shiny highlight at the top-left.
                    Vector2 g = p - new Vector2(-0.22f, 0.32f);
                    g.x /= 0.32f;
                    g.y /= 0.18f;
                    float gloss = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(1f - g.magnitude));
                    c = Color.Lerp(c, Color.white, gloss * 0.75f * (1f - rim));

                    c.a = alpha;
                    pixels[y * size + x] = c;
                }
            }

            return pixels;
        }

        /// <summary>Distance from point p to the edge of this gem's shape (negative = inside).</summary>
        static float ShapeDistance(GemType type, Vector2 p)
        {
            switch (type)
            {
                case GemType.Ruby: // rounded square
                    return RoundedBoxDistance(p, new Vector2(0.72f, 0.72f), 0.22f);

                case GemType.Sapphire: // circle
                    return p.magnitude - 0.82f;

                case GemType.Emerald: // diamond = a rounded square rotated 45 degrees
                {
                    const float inv = 0.70710678f;
                    var rotated = new Vector2((p.x + p.y) * inv, (p.y - p.x) * inv);
                    return RoundedBoxDistance(rotated, new Vector2(0.6f, 0.6f), 0.12f);
                }

                case GemType.Topaz: // five-pointed star (nudged down so it looks centred)
                    return StarDistance(p + new Vector2(0f, 0.08f), 0.88f, 0.55f) - 0.06f;

                case GemType.Amethyst: // hexagon
                    return HexagonDistance(p, 0.70f) - 0.08f;

                default:
                    return p.magnitude - 0.8f;
            }
        }

        // The distance functions below are standard 2D SDF formulas
        // (see Inigo Quilez's "2D distance functions" article).

        static float RoundedBoxDistance(Vector2 p, Vector2 halfSize, float radius)
        {
            var q = new Vector2(Mathf.Abs(p.x) - halfSize.x + radius, Mathf.Abs(p.y) - halfSize.y + radius);
            return Vector2.Max(q, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - radius;
        }

        static float HexagonDistance(Vector2 p, float radius)
        {
            var k = new Vector3(-0.866025404f, 0.5f, 0.577350269f);
            var kxy = new Vector2(k.x, k.y);
            p = new Vector2(Mathf.Abs(p.x), Mathf.Abs(p.y));
            p -= 2f * Mathf.Min(Vector2.Dot(kxy, p), 0f) * kxy;
            p -= new Vector2(Mathf.Clamp(p.x, -k.z * radius, k.z * radius), radius);
            return p.magnitude * Mathf.Sign(p.y);
        }

        static float StarDistance(Vector2 p, float radius, float innerRatio)
        {
            var k1 = new Vector2(0.809016994375f, -0.587785252292f);
            var k2 = new Vector2(-k1.x, k1.y);
            p.x = Mathf.Abs(p.x);
            p -= 2f * Mathf.Max(Vector2.Dot(k1, p), 0f) * k1;
            p -= 2f * Mathf.Max(Vector2.Dot(k2, p), 0f) * k2;
            p.x = Mathf.Abs(p.x);
            p.y -= radius;
            Vector2 ba = innerRatio * new Vector2(-k1.y, k1.x) - new Vector2(0f, 1f);
            float h = Mathf.Clamp(Vector2.Dot(p, ba) / Vector2.Dot(ba, ba), 0f, radius);
            return (p - ba * h).magnitude * Mathf.Sign(p.y * ba.x - p.x * ba.y);
        }

        static float TriangleDistance(Vector2 p, float radius)
        {
            const float k = 1.7320508f; // √3
            p.x = Mathf.Abs(p.x) - radius;
            p.y += radius / k;
            if (p.x + k * p.y > 0f)
                p = new Vector2(p.x - k * p.y, -k * p.x - p.y) / 2f;
            p.x -= Mathf.Clamp(p.x, -2f * radius, 0f);
            return -p.magnitude * Mathf.Sign(p.y);
        }

        // ------------------------------------------------------------------ shard

        static Sprite CreateShard(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            float pixelSize = 2f / size;
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var p = new Vector2((x + 0.5f) / size * 2f - 1f, (y + 0.5f) / size * 2f - 1f);
                    float distance = TriangleDistance(p, 0.75f);
                    float alpha = Mathf.Clamp01(0.5f - distance / pixelSize);

                    // Brighter towards the top so the shard looks a little faceted.
                    float shade = Mathf.Lerp(0.75f, 1f, Mathf.Clamp01(p.y * 0.5f + 0.5f));
                    pixels[y * size + x] = new Color(shade, shade, shade, alpha);
                }
            }
            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        // ------------------------------------------------------------------ rounded square

        static Sprite CreateRoundedSquare(int size, int cornerRadius)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            float half = size / 2f;
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var p = new Vector2(x + 0.5f - half, y + 0.5f - half);
                    float distance = RoundedBoxDistance(p, new Vector2(half, half), cornerRadius);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(0.5f - distance));
                }
            }
            texture.SetPixels(pixels);
            texture.Apply();

            // The border tells Unity which part is "corner" so 9-slicing keeps corners round.
            var border = new Vector4(cornerRadius, cornerRadius, cornerRadius, cornerRadius);
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f),
                size, 0, SpriteMeshType.FullRect, border);
        }
    }
}
