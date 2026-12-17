using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// Easing functions: maths curves that change HOW an animation moves from start to end.
    /// They all take t from 0 to 1 (how far through the animation we are) and return the
    /// "eased" progress. See easings.net for a picture of each one.
    ///
    ///   Linear      ──── constant speed (feels robotic)
    ///   EaseOutCubic fast start, gentle stop (feels natural)
    ///   EaseOutBack  overshoots a little, then settles (feels bouncy and fun)
    /// </summary>
    public static class Easing
    {
        public static float EaseOutCubic(float t)
        {
            float u = 1f - Mathf.Clamp01(t);
            return 1f - u * u * u;
        }

        public static float EaseOutBack(float t)
        {
            const float c1 = 1.70158f; // how far it overshoots
            const float c3 = c1 + 1f;
            float u = Mathf.Clamp01(t) - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }

        /// <summary>Slow start, then faster and faster (like something falling). Good for "whoosh into place".</summary>
        public static float EaseInCubic(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * t;
        }

        /// <summary>Slow start, fast middle, slow end, but stronger than SmoothStep.</summary>
        public static float EaseInOutCubic(float t)
        {
            t = Mathf.Clamp01(t);
            if (t < 0.5f)
                return 4f * t * t * t;
            float u = -2f * t + 2f;
            return 1f - u * u * u / 2f;
        }

        /// <summary>Slow start, fast middle, slow end (a cubic Hermite curve).</summary>
        public static float SmoothStep(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        /// <summary>
        /// A "cubic-bezier" ease, the same curve Rive, CSS and After Effects use. The curve runs
        /// from (0,0) to (1,1) and is bent by two handles, (x1,y1) and (x2,y2). x is time, y is
        /// progress. A y above 1 overshoots (springy); (0.55,0,1,0.45) is a fast ease-in.
        /// The catch: we know the TIME (x), but the curve is defined by a hidden parameter u,
        /// so we first search for the u whose x matches, then return the y at that u.
        /// </summary>
        public static float CubicBezier(float x1, float y1, float x2, float y2, float t)
        {
            t = Mathf.Clamp01(t);
            float u = t; // first guess
            // Newton's method: jump along the slope towards x(u) = t. A few steps are plenty.
            for (int i = 0; i < 8; i++)
            {
                float error = BezierAxis(x1, x2, u) - t;
                if (Mathf.Abs(error) < 1e-5f)
                    break;
                float slope = BezierSlope(x1, x2, u);
                if (Mathf.Abs(slope) < 1e-6f)
                    break;
                u = Mathf.Clamp01(u - error / slope);
            }
            return BezierAxis(y1, y2, u);
        }

        // One axis of a cubic Bezier whose ends are 0 and 1: 3(1-u)²u·a + 3(1-u)u²·b + u³
        static float BezierAxis(float a, float b, float u)
        {
            float v = 1f - u;
            return 3f * v * v * u * a + 3f * v * u * u * b + u * u * u;
        }

        static float BezierSlope(float a, float b, float u)
        {
            float v = 1f - u;
            return 3f * v * v * a + 6f * v * u * (b - a) + 3f * u * u * (1f - b);
        }

        /// <summary>
        /// Elastic ease-out: shoots past the end and wobbles back like a spring.
        /// "period" is how long one wobble lasts (as a fraction of the animation), "amplitude"
        /// how far it overshoots. As in Robert Penner's classic version, an amplitude below 1
        /// is treated as 1, so the curve always starts exactly at 0.
        /// </summary>
        public static float ElasticOut(float t, float amplitude = 1f, float period = 0.3f)
        {
            t = Mathf.Clamp01(t);
            if (t <= 0f || t >= 1f)
                return t;
            float a = Mathf.Max(1f, amplitude);
            float s = period / (2f * Mathf.PI) * Mathf.Asin(1f / a); // phase shift so it starts at 0
            return a * Mathf.Pow(2f, -10f * t) * Mathf.Sin((t - s) * (2f * Mathf.PI) / period) + 1f;
        }
    }
}
