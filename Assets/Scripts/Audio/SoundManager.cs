using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// Plays sound effects in response to what happens in the game.
    ///
    /// Like CameraShake, it only LISTENS to events from the BoardManager and GameManager.
    /// Neither of those scripts knows that sound exists.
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
                gameManager.StateChanged += OnStateChanged;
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
                gameManager.StateChanged -= OnStateChanged;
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
