using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// HIT-STOP: on a really big moment ("Amazing!", "Spectacular!") the board freezes for a
    /// split second. Fighting games do this on every heavy punch. The brain reads the tiny
    /// pause as weight and impact, even though it's only 0.05 to 0.08 seconds.
    ///
    /// How: Time.timeScale is Unity's global "game speed" (1 = normal, 0 = frozen). Everything
    /// that moves with Time.deltaTime (falling gems, shards) slows down. Things that use
    /// Time.unscaledDeltaTime (the UI, the camera shake) keep going, which is what we want.
    ///
    /// The rules that keep it safe (from the game-feel skill):
    ///   - ONE owner: only this script changes Time.timeScale, so nothing fights over it.
    ///   - Measured in REAL time: a timer that uses scaled time would never finish while frozen.
    ///   - Overlapping hits share one deadline and restore the speed from before the FIRST hit.
    ///   - Always restored when this object is disabled, so the game can't get stuck frozen.
    /// </summary>
    public class HitStop : MonoBehaviour
    {
        [Tooltip("Freeze length for an \"Amazing!\" (combo level 3), in real seconds.")]
        [SerializeField] float amazingDuration = 0.05f;
        [Tooltip("Freeze length for \"Spectacular!\" (combo level 4+), in real seconds.")]
        [SerializeField] float spectacularDuration = 0.08f;
        [Tooltip("Game speed during the freeze. A tiny bit above 0 feels less like a glitch.")]
        [SerializeField, Range(0f, 0.3f)] float frozenSpeed = 0.05f;

        BoardManager board;
        double until;      // real time (seconds since start) when the freeze ends; 0 = not frozen
        float previous;    // the game speed to go back to

        void Awake()
        {
            board = FindAnyObjectByType<BoardManager>();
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
            Restore();
        }

        void OnMatchesCleared(MatchClearInfo info)
        {
            if (info.ComboLevel >= 4)
                Freeze(spectacularDuration);
            else if (info.ComboLevel == 3)
                Freeze(amazingDuration);
        }

        public void Freeze(float duration)
        {
            if (!isActiveAndEnabled || duration <= 0f)
                return;

            if (until == 0)
                previous = Time.timeScale; // remember the speed from before the FIRST freeze
            until = System.Math.Max(until, Time.realtimeSinceStartupAsDouble + duration);
            Time.timeScale = Mathf.Min(Time.timeScale, frozenSpeed);
        }

        void Update()
        {
            if (until > 0 && Time.realtimeSinceStartupAsDouble >= until)
                Restore();
        }

        void Restore()
        {
            if (until == 0)
                return;
            Time.timeScale = previous;
            until = 0;
        }
    }
}
