using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// Shakes the camera on big moments (chain reactions, long matches).
    ///
    /// It uses the "trauma" technique many games use:
    ///   - Big events ADD trauma (a number from 0 to 1).
    ///   - Trauma fades away over time.
    ///   - The shake strength is trauma SQUARED, so small events barely shake
    ///     and big events shake a lot (0.3² = 0.09, but 0.9² = 0.81).
    ///   - The movement comes from Perlin noise, a smooth random wave, so the camera
    ///     sways naturally instead of jittering like pure random numbers would.
    ///
    /// Runs after CameraFitter (DefaultExecutionOrder), which sets the camera's "resting"
    /// position each frame. This script then adds the shake offset on top.
    /// </summary>
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(Camera))]
    public class CameraShake : MonoBehaviour
    {
        [Tooltip("Set to 0 to turn screen shake off (some players get motion sick).")]
        [SerializeField, Range(0f, 1f)] float intensity = 1f;
        [Tooltip("Furthest the camera moves, in world units.")]
        [SerializeField] float maxOffset = 0.3f;
        [Tooltip("Biggest tilt, in degrees.")]
        [SerializeField] float maxRoll = 2f;
        [Tooltip("How fast the camera sways back and forth.")]
        [SerializeField] float frequency = 22f;
        [Tooltip("How much trauma disappears per second.")]
        [SerializeField] float recoveryPerSecond = 1.6f;

        [SerializeField] BoardManager board;

        float trauma;
        float seed;

        void Awake()
        {
            if (board == null)
                board = FindAnyObjectByType<BoardManager>();
            seed = Random.value * 100f;
        }

        void OnEnable()
        {
            if (board != null)
                board.MatchesCleared += OnMatchesCleared;
        }

        void OnDisable()
        {
            if (board != null)
                board.MatchesCleared -= OnMatchesCleared;
            transform.rotation = Quaternion.identity;
        }

        /// <summary>Add some shake. 0.2 = a nudge, 0.5 = a solid hit, 1 = an earthquake.</summary>
        public void AddTrauma(float amount)
        {
            trauma = Mathf.Clamp01(trauma + amount);
        }

        void OnMatchesCleared(MatchClearInfo info)
        {
            // Ordinary matches don't shake. Shaking constantly gets annoying fast.
            if (info.ComboLevel <= 0)
                return;

            AddTrauma(0.2f + 0.12f * info.ComboLevel);
        }

        void LateUpdate()
        {
            if (trauma <= 0f)
            {
                transform.rotation = Quaternion.identity;
                return;
            }

            float shake = trauma * trauma * intensity;
            float time = Time.unscaledTime * frequency;

            // PerlinNoise returns a smooth value between 0 and 1; "* 2 - 1" turns it into -1..1.
            // Each axis reads the noise at a different place (seed, seed + 1...) so they move independently.
            float offsetX = (Mathf.PerlinNoise(seed, time) * 2f - 1f) * maxOffset * shake;
            float offsetY = (Mathf.PerlinNoise(seed + 1f, time) * 2f - 1f) * maxOffset * shake;
            float roll = (Mathf.PerlinNoise(seed + 2f, time) * 2f - 1f) * maxRoll * shake;

            transform.position += new Vector3(offsetX, offsetY, 0f);
            transform.rotation = Quaternion.Euler(0f, 0f, roll);

            // Real (unscaled) time: the shake keeps settling even while a hit-stop freezes the game.
            trauma = Mathf.Max(0f, trauma - recoveryPerSecond * Time.unscaledDeltaTime);
        }
    }
}
