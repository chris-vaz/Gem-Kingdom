using System.Collections.Generic;
using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// A keyframe animation for ONE number (a scale, an angle, an opacity...), the same idea as
    /// a row on a Rive or Unity timeline.
    ///
    /// A KEYFRAME says "at frame F, the value is V". Between two keyframes the value travels
    /// from one to the next, and the FIRST keyframe's interpolation decides how:
    ///   Hold    stay put, then jump at the next keyframe
    ///   Linear  constant speed
    ///   Cubic   a cubic-bezier ease (Easing.CubicBezier)
    ///   Elastic a springy overshoot (Easing.ElasticOut)
    /// Frames are counted at 60 per second, like Rive, so the numbers here match
    /// Rive/win_stars.rml one for one.
    ///
    /// Usage (reads like the timeline):
    ///   var scale = new KeyframeTrack()
    ///       .Hold(0, 0f)
    ///       .Cubic(21, 2.2f, 0.55f, 0f, 1f, 0.45f)
    ///       .Elastic(30, 1.15f, 0.6f, 0.4f)
    ///       .Key(56, 1f);
    ///   float s = scale.Evaluate(frame);
    /// </summary>
    public class KeyframeTrack
    {
        public const float FramesPerSecond = 60f;

        enum Interpolation { Hold, Linear, Cubic, Elastic }

        struct Keyframe
        {
            public float frame;
            public float value;
            public Interpolation interpolation;
            public Vector4 curve; // cubic: x1, y1, x2, y2.  elastic: amplitude, period
        }

        readonly List<Keyframe> keys = new List<Keyframe>();

        /// <summary>The last keyframe's frame: the track has finished after this.</summary>
        public float EndFrame => keys.Count > 0 ? keys[keys.Count - 1].frame : 0f;

        /// <summary>A keyframe that holds its value until the next one (Rive's default).</summary>
        public KeyframeTrack Hold(float frame, float value) => Add(frame, value, Interpolation.Hold, Vector4.zero);

        /// <summary>Same as Hold; reads better for the last keyframe of a track.</summary>
        public KeyframeTrack Key(float frame, float value) => Hold(frame, value);

        public KeyframeTrack Linear(float frame, float value) => Add(frame, value, Interpolation.Linear, Vector4.zero);

        public KeyframeTrack Cubic(float frame, float value, float x1, float y1, float x2, float y2) =>
            Add(frame, value, Interpolation.Cubic, new Vector4(x1, y1, x2, y2));

        /// <summary>Rive's "ease out" cubic (0, 0, 0.58, 1): starts fast, settles gently.</summary>
        public KeyframeTrack EaseOut(float frame, float value) => Cubic(frame, value, 0f, 0f, 0.58f, 1f);

        public KeyframeTrack Elastic(float frame, float value, float amplitude, float period) =>
            Add(frame, value, Interpolation.Elastic, new Vector4(amplitude, period, 0f, 0f));

        KeyframeTrack Add(float frame, float value, Interpolation interpolation, Vector4 curve)
        {
            keys.Add(new Keyframe { frame = frame, value = value, interpolation = interpolation, curve = curve });
            return this;
        }

        /// <summary>The value at a (possibly fractional) frame.</summary>
        public float Evaluate(float frame)
        {
            if (keys.Count == 0)
                return 0f;
            if (frame <= keys[0].frame)
                return keys[0].value;

            for (int i = 0; i < keys.Count - 1; i++)
            {
                Keyframe from = keys[i];
                Keyframe to = keys[i + 1];
                if (frame >= to.frame)
                    continue;

                // How far between the two keyframes we are, from 0 to 1...
                float t = (frame - from.frame) / (to.frame - from.frame);
                // ...bent by the first keyframe's curve...
                float eased;
                switch (from.interpolation)
                {
                    case Interpolation.Linear: eased = t; break;
                    case Interpolation.Cubic: eased = Easing.CubicBezier(from.curve.x, from.curve.y, from.curve.z, from.curve.w, t); break;
                    case Interpolation.Elastic: eased = Easing.ElasticOut(t, from.curve.x, from.curve.y); break;
                    default: eased = 0f; break; // Hold
                }
                // ...then blended. LerpUnclamped, so springy curves may overshoot past the end value.
                return Mathf.LerpUnclamped(from.value, to.value, eased);
            }

            return keys[keys.Count - 1].value;
        }
    }
}
