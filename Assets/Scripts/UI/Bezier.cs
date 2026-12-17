using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// Bezier curves: smooth curved paths defined by a few "control points".
    ///
    /// A QUADRATIC Bezier has three points:
    ///   p0 = where it starts, p2 = where it ends, p1 = a "magnet" in between.
    /// The path starts heading towards p1, bends, and arrives at p2. It never actually touches
    /// p1; p1 only pulls the curve towards it. Move p1 and the whole arc changes shape.
    ///
    ///          p1 (magnet)
    ///         .  .
    ///       .      .
    ///     p0         p2
    ///
    /// The formula mixes the three points with weights that change as t goes from 0 to 1:
    ///   B(t) = (1-t)² p0  +  2(1-t)t p1  +  t² p2
    /// At t=0 only p0 counts, at t=1 only p2 counts, and in between p1 pulls the path sideways.
    /// (It's the same as "lerp between two lerps": lerp(lerp(p0,p1,t), lerp(p1,p2,t), t).)
    ///
    /// Games use them for anything that should fly in an arc: collected gems, coins, projectiles.
    /// Rive and every animation tool use CUBIC Beziers (two magnets) for their easing curves.
    /// </summary>
    public static class Bezier
    {
        public static Vector2 Quadratic(Vector2 p0, Vector2 p1, Vector2 p2, float t)
        {
            float u = 1f - t;
            return u * u * p0 + 2f * u * t * p1 + t * t * p2;
        }
    }
}
