using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// Makes a UI element's scale behave like it's on a SPRING, so it wobbles and settles
    /// instead of snapping. Used for squishy buttons and for "punching" numbers when they change.
    ///
    /// The physics is Hooke's law for springs, plus damping (friction):
    ///   acceleration = stiffness × (target − scale) − damping × velocity
    /// A stiffer spring snaps back faster; more damping means less wobble.
    /// </summary>
    public class UiSpring : MonoBehaviour
    {
        [SerializeField] float stiffness = 380f;
        [SerializeField] float damping = 16f;

        /// <summary>The scale the spring pulls towards (1 = normal size).</summary>
        public float Target { get; set; } = 1f;

        float scale = 1f;
        float velocity;

        /// <summary>Give the spring a sudden push. Positive = grow, negative = shrink.</summary>
        public void Kick(float impulse)
        {
            velocity += impulse;
        }

        void OnDisable()
        {
            // Reset, so it doesn't continue a half-finished wobble next time it appears.
            scale = Target;
            velocity = 0f;
            transform.localScale = Vector3.one * scale;
        }

        void Update()
        {
            // Unscaled time keeps the UI springy even if the game is paused (Time.timeScale = 0).
            // Capping dt stops the spring from "exploding" after a long frame (e.g. a lag spike).
            float dt = Mathf.Min(Time.unscaledDeltaTime, 1f / 30f);

            float acceleration = stiffness * (Target - scale) - damping * velocity;
            velocity += acceleration * dt;
            scale += velocity * dt;

            transform.localScale = Vector3.one * scale;
        }
    }
}
