using System;
using UnityEngine;
using UnityEngine.UI;

namespace GemKingdom
{
    /// <summary>
    /// A collected goal gem flying from the board into its goal counter at the top of the screen.
    ///
    /// This is a big part of why commercial match-3 games feel rewarding: you SEE your progress
    /// travel to the counter, and the counter only ticks down when the gem lands. The player's
    /// eye follows the gem, so they always know what they just achieved.
    ///
    /// The flight has three beats:
    ///   1. Lift:   the gem swells a little (squash-and-stretch style "anticipation").
    ///   2. Travel: it follows a curved Bezier arc into the counter (SmoothStep easing).
    ///   3. Land:   it shrinks into the counter, which then punches (GameUI kicks its spring).
    ///
    /// It runs on UNSCALED time, so a hit-stop freeze on the board doesn't freeze the UI.
    /// </summary>
    public class GoalFlyer : MonoBehaviour
    {
        const float LiftTime = 0.1f;
        const float LiftScale = 1.3f;
        const float EndScale = 0.55f;

        /// <summary>Raised when any flyer lands (SoundManager plays a "tick").</summary>
        public static event Action Arrived;

        RectTransform rect;
        RectTransform target;   // the goal icon we fly into (it may move while we fly, so re-read it)
        RectTransform space;    // the canvas area our positions are measured in
        Vector2 start;
        Vector2 bend;           // sideways push for the Bezier's middle control point
        float duration;
        float delay;
        float age;
        float startScale;
        Action onArrive;

        /// <summary>
        /// Launch a flyer. Positions are in "space" (the canvas root) local coordinates.
        /// size: the gem's size on screen, in canvas units, so the flyer starts exactly over the gem.
        /// </summary>
        public static GoalFlyer Launch(RectTransform space, Sprite sprite, Vector2 start, float size,
            RectTransform target, float delay, Action onArrive)
        {
            RectTransform rect = UiKit.Box("GoalFlyer", space, new Vector2(0.5f, 0.5f), Vector2.one * size);
            rect.anchoredPosition = start;
            Image image = UiKit.AddImage(rect, sprite);
            image.preserveAspect = true;
            image.raycastTarget = false;

            var flyer = rect.gameObject.AddComponent<GoalFlyer>();
            flyer.rect = rect;
            flyer.space = space;
            flyer.target = target;
            flyer.start = start;
            flyer.delay = delay;
            flyer.onArrive = onArrive;
            flyer.startScale = 1f;

            // Farther gems take a little longer, but never so long that the player waits.
            float distance = Vector2.Distance(start, flyer.TargetPosition());
            flyer.duration = Mathf.Lerp(0.38f, 0.6f, Mathf.InverseLerp(300f, 1500f, distance));

            // Bend the arc to one side at random, so a burst of gems fans out instead of
            // travelling in one boring line.
            float side = UnityEngine.Random.value < 0.5f ? -1f : 1f;
            flyer.bend = new Vector2(side * UnityEngine.Random.Range(0.25f, 0.45f) * distance, -0.1f * distance);

            rect.localScale = Vector3.zero; // hidden until its delay is over
            return flyer;
        }

        Vector2 TargetPosition()
        {
            // The icon's world position, converted into our canvas space.
            return space.InverseTransformPoint(target.position);
        }

        void Update()
        {
            age += Time.unscaledDeltaTime;
            float t = age - delay;
            if (t < 0f)
                return;

            if (target == null) // the level changed while we were flying
            {
                Finish();
                return;
            }

            // Beat 1: lift. Swell up in place.
            if (t < LiftTime)
            {
                float lift = Easing.EaseOutBack(t / LiftTime);
                rect.localScale = Vector3.one * Mathf.LerpUnclamped(startScale, LiftScale, lift);
                return;
            }

            // Beat 2: travel along the arc. SmoothStep = it gets going quickly, then glides into the
            // counter. (A strong ease-in looked sluggish: the gem seemed to hang over the board.)
            float progress = Mathf.Clamp01((t - LiftTime) / duration);
            float eased = Easing.SmoothStep(progress);

            Vector2 end = TargetPosition();
            Vector2 middle = (start + end) * 0.5f + bend;  // the Bezier "magnet"
            rect.anchoredPosition = Bezier.Quadratic(start, middle, end, eased);
            rect.localScale = Vector3.one * Mathf.Lerp(LiftScale, EndScale, eased);
            rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(progress * Mathf.PI) * 25f * Mathf.Sign(bend.x));

            // Beat 3: land.
            if (progress >= 1f)
                Finish();
        }

        void Finish()
        {
            onArrive?.Invoke();
            Arrived?.Invoke();
            Destroy(gameObject);
        }
    }
}
