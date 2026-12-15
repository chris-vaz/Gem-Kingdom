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

        /// <summary>Slow start, fast middle, slow end (a cubic Hermite curve).</summary>
        public static float SmoothStep(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }
    }
}
