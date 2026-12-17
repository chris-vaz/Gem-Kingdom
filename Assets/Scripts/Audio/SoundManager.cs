using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// Plays sound effects in response to what happens in the game.
    ///
    /// Like CameraShake, it only LISTENS to events from the BoardManager and GameManager,
    /// plus two from the UI: GoalFlyer.Arrived (a goal gem reached its counter) and
    /// WinCelebration.StarLanded (a celebration star just landed in its socket).
    /// None of those scripts knows that sound exists.
    ///
    /// Why several AudioSources ("voices")? One AudioSource can only have one pitch at a
    /// time. A cascade plays chimes at rising pitches that overlap, so we keep a few sources
    /// and take turns using them (a tiny "pool").
    /// </summary>
    public class SoundManager : MonoBehaviour
    {
        const int VoiceCount = 8;

        /// <summary>
        /// Each cascade step plays the match chime one note higher, using the notes of a
        /// "pentatonic" scale (numbers are semitones). Pentatonic notes always sound nice
        /// together, which is why so many games use them for rising combo sounds.
        /// </summary>
        static readonly int[] CascadeSemitones = { 0, 2, 4, 7, 9, 12, 14, 16, 19, 21, 24 };

        [SerializeField, Range(0f, 1f)] float volume = 0.7f;

        [SerializeField] BoardManager board;
        [SerializeField] GameManager gameManager;

        AudioSource[] voices;
        int nextVoice;

        AudioClip swapClip, invalidClip, matchClip, comboClip, winClip, loseClip, shuffleClip, clickClip;
        AudioClip goalTickClip, starClip, warningClip;
        float lastTickTime;
        int tickStreak;

        void Awake()
        {
            if (board == null)
                board = FindAnyObjectByType<BoardManager>();
            if (gameManager == null)
                gameManager = FindAnyObjectByType<GameManager>();

            voices = new AudioSource[VoiceCount];
            for (int i = 0; i < VoiceCount; i++)
            {
                voices[i] = gameObject.AddComponent<AudioSource>();
                voices[i].playOnAwake = false;
                voices[i].spatialBlend = 0f; // 0 = plain 2D sound, the same volume everywhere
            }

            swapClip = SoundSynth.Swap();
            invalidClip = SoundSynth.Invalid();
            matchClip = SoundSynth.Match();
            comboClip = SoundSynth.Combo();
            winClip = SoundSynth.Win();
            loseClip = SoundSynth.Lose();
            shuffleClip = SoundSynth.Shuffle();
            clickClip = SoundSynth.Click();
            goalTickClip = SoundSynth.GoalTick();
            starClip = SoundSynth.Star();
            warningClip = SoundSynth.Warning();
        }

        void OnEnable()
        {
            if (board != null)
            {
                board.SwapStarted += OnSwapStarted;
                board.SwapRejected += OnSwapRejected;
                board.MatchesCleared += OnMatchesCleared;
                board.BoardShuffled += OnBoardShuffled;
            }
            if (gameManager != null)
            {
                gameManager.StateChanged += OnStateChanged;
                gameManager.LowMovesReached += OnLowMovesReached;
            }
            GoalFlyer.Arrived += OnGoalGemArrived;
            WinCelebration.StarLanded += OnStarLanded;
            ButtonJuice.Clicked += OnButtonClicked;
        }

        // Always unsubscribe from what you subscribed to. Otherwise a destroyed object
        // can still be called by the event and cause errors.
        void OnDisable()
        {
            if (board != null)
            {
                board.SwapStarted -= OnSwapStarted;
                board.SwapRejected -= OnSwapRejected;
                board.MatchesCleared -= OnMatchesCleared;
                board.BoardShuffled -= OnBoardShuffled;
            }
            if (gameManager != null)
            {
                gameManager.StateChanged -= OnStateChanged;
                gameManager.LowMovesReached -= OnLowMovesReached;
            }
            GoalFlyer.Arrived -= OnGoalGemArrived;
            WinCelebration.StarLanded -= OnStarLanded;
            ButtonJuice.Clicked -= OnButtonClicked;
        }

        // ---------------------------------------------------------------- reactions

        void OnSwapStarted() => Play(swapClip, pitch: Random.Range(0.95f, 1.05f));

        void OnSwapRejected() => Play(invalidClip);

        void OnBoardShuffled() => Play(shuffleClip);

        void OnButtonClicked() => Play(clickClip, pitch: Random.Range(0.96f, 1.04f));

        void OnMatchesCleared(MatchClearInfo info)
        {
            int step = Mathf.Min(info.Cascade - 1, CascadeSemitones.Length - 1);

            // Music maths: going up one semitone multiplies the frequency by the 12th root of 2.
            // So "pitch = 2^(semitones / 12)" and 12 semitones = an octave = double the pitch.
            float pitch = Mathf.Pow(2f, CascadeSemitones[step] / 12f);
            Play(matchClip, pitch);

            if (info.ComboLevel > 0)
                Play(comboClip, volumeScale: 0.8f);
        }

        void OnLowMovesReached(int movesLeft) => Play(warningClip);

        /// <summary>
        /// A flying goal gem landed. Gems that land in quick succession climb the pentatonic
        /// scale, so a stream of gems sounds like a little run of notes, not a machine gun.
        /// </summary>
        void OnGoalGemArrived()
        {
            tickStreak = Time.unscaledTime - lastTickTime < 0.25f ? tickStreak + 1 : 0;
            lastTickTime = Time.unscaledTime;
            int step = Mathf.Min(tickStreak, CascadeSemitones.Length - 1);
            Play(goalTickClip, Mathf.Pow(2f, CascadeSemitones[step] / 12f), volumeScale: 0.8f);
        }

        /// <summary>Each star rings higher than the last: 1st = the base note, 2nd = +4, 3rd = +7 semitones (a major chord).</summary>
        void OnStarLanded(int starNumber)
        {
            int[] chord = { 0, 4, 7 };
            int semitones = chord[Mathf.Clamp(starNumber - 1, 0, chord.Length - 1)];
            Play(starClip, Mathf.Pow(2f, semitones / 12f));
        }

        void OnStateChanged(GameState state)
        {
            if (state == GameState.Won)
                Play(winClip);
            else if (state == GameState.Lost)
                Play(loseClip);
            else if (state == GameState.LevelIntro)
                Play(shuffleClip, volumeScale: 0.7f); // a "whoosh" as the gems rain in behind the intro popup
        }

        // ---------------------------------------------------------------- playback

        void Play(AudioClip clip, float pitch = 1f, float volumeScale = 1f)
        {
            // The player's sound setting (title screen or bottom-bar button), saved between sessions.
            if (!GameSettings.SoundOn || clip == null)
                return;

            AudioSource voice = voices[nextVoice];
            nextVoice = (nextVoice + 1) % VoiceCount; // round-robin: take turns

            voice.clip = clip;
            voice.pitch = pitch;
            voice.volume = volume * volumeScale;
            voice.Play();
        }
    }
}
