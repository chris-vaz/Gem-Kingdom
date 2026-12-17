using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// Makes the game's sound effects with code, so the prototype needs no audio files
    /// (the same idea as GemSpriteFactory drawing the gems).
    ///
    /// How digital sound works: a speaker cone moves back and forth, and a sound file is just
    /// a long list of numbers between -1 and 1 saying where the cone should be. We play
    /// 44,100 of these numbers ("samples") every second.
    ///   - A smooth wave repeating 440 times a second sounds like the note A (440 Hz).
    ///   - Higher frequency = higher pitch. Bigger numbers = louder.
    ///   - An "envelope" shapes the volume over time: a fast start and a fade-out make a
    ///     "ding"; without it you'd hear a flat beep with clicks at both ends.
    ///
    /// LATER: when you have real sound files, put them in the project and use those instead.
    /// </summary>
    public static class SoundSynth
    {
        public const int SampleRate = 44100;

        public enum Wave { Sine, Triangle, Square, Noise }

        // Note frequencies in Hz (C5 = the C an octave above middle C).
        const float C4 = 261.63f, E4 = 329.63f, G4 = 392.00f;
        const float C5 = 523.25f, E5 = 659.25f, G5 = 783.99f, C6 = 1046.50f;
        const float E6 = 1318.51f, GSharp6 = 1661.22f, B6 = 1975.53f;

        static readonly System.Random noise = new System.Random(12345);

        // ------------------------------------------------------------------ the sounds

        /// <summary>A quick rising "whip" when two gems swap.</summary>
        public static AudioClip Swap()
        {
            float[] buffer = NewBuffer(0.1f);
            AddTone(buffer, 0f, 0.09f, 500f, 820f, Wave.Sine, 0.35f, sharpness: 1.5f);
            return ToClip("Swap", buffer);
        }

        /// <summary>A soft two-note "nuh-uh" when a swap doesn't match.</summary>
        public static AudioClip Invalid()
        {
            float[] buffer = NewBuffer(0.22f);
            AddTone(buffer, 0f, 0.08f, 330f, 320f, Wave.Triangle, 0.35f);
            AddTone(buffer, 0.09f, 0.12f, 247f, 235f, Wave.Triangle, 0.35f);
            return ToClip("Invalid", buffer);
        }

        /// <summary>
        /// A bell-like chime when gems are matched. A real bell rings at several frequencies
        /// at once ("harmonics"): here the main note plus 2x and 3x its frequency, quieter.
        /// </summary>
        public static AudioClip Match()
        {
            float[] buffer = NewBuffer(0.5f);
            AddTone(buffer, 0f, 0.48f, E5, E5, Wave.Sine, 0.40f, sharpness: 2.5f);
            AddTone(buffer, 0f, 0.30f, E5 * 2f, E5 * 2f, Wave.Sine, 0.14f, sharpness: 3f);
            AddTone(buffer, 0f, 0.18f, E5 * 3f, E5 * 3f, Wave.Sine, 0.06f, sharpness: 3f);
            AddTone(buffer, 0f, 0.015f, 0f, 0f, Wave.Noise, 0.08f); // a tiny "tick" at the start
            return ToClip("Match", buffer);
        }

        /// <summary>A sparkly three-note flourish for combo callouts ("Great!").</summary>
        public static AudioClip Combo()
        {
            float[] buffer = NewBuffer(0.4f);
            AddTone(buffer, 0.00f, 0.22f, E6, E6, Wave.Sine, 0.18f, sharpness: 2f);
            AddTone(buffer, 0.06f, 0.22f, GSharp6, GSharp6, Wave.Sine, 0.18f, sharpness: 2f);
            AddTone(buffer, 0.12f, 0.26f, B6, B6, Wave.Sine, 0.18f, sharpness: 2f);
            return ToClip("Combo", buffer);
        }

        /// <summary>A happy rising arpeggio (C, E, G, high C) for winning a level.</summary>
        public static AudioClip Win()
        {
            float[] buffer = NewBuffer(1.1f);
            float[] notes = { C5, E5, G5, C6 };
            for (int i = 0; i < notes.Length; i++)
            {
                bool last = i == notes.Length - 1;
                float duration = last ? 0.7f : 0.2f;
                AddTone(buffer, i * 0.11f, duration, notes[i], notes[i], Wave.Sine, 0.28f, sharpness: 1.2f);
                AddTone(buffer, i * 0.11f, duration, notes[i], notes[i], Wave.Triangle, 0.10f, sharpness: 1.2f);
            }
            return ToClip("Win", buffer);
        }

        /// <summary>A sad falling "wah-wah-wahh" for running out of moves.</summary>
        public static AudioClip Lose()
        {
            float[] buffer = NewBuffer(1.1f);
            AddTone(buffer, 0.0f, 0.25f, G4, G4, Wave.Triangle, 0.32f, sharpness: 1.2f);
            AddTone(buffer, 0.22f, 0.25f, E4, E4, Wave.Triangle, 0.32f, sharpness: 1.2f);
            AddTone(buffer, 0.44f, 0.6f, C4, C4 * 0.95f, Wave.Triangle, 0.32f, sharpness: 1f); // bends down
            return ToClip("Lose", buffer);
        }

        /// <summary>A short, soft "pop" for pressing UI buttons.</summary>
        public static AudioClip Click()
        {
            float[] buffer = NewBuffer(0.07f);
            AddTone(buffer, 0f, 0.06f, 900f, 520f, Wave.Sine, 0.35f, sharpness: 3f);
            AddTone(buffer, 0f, 0.008f, 0f, 0f, Wave.Noise, 0.06f);
            return ToClip("Click", buffer);
        }

        /// <summary>A tiny bright "plink" when a flying goal gem lands in its counter.</summary>
        public static AudioClip GoalTick()
        {
            float[] buffer = NewBuffer(0.12f);
            AddTone(buffer, 0f, 0.11f, G5 * 2f, G5 * 2f, Wave.Sine, 0.22f, sharpness: 3f);
            AddTone(buffer, 0f, 0.05f, G5 * 4f, G5 * 4f, Wave.Sine, 0.06f, sharpness: 4f);
            return ToClip("GoalTick", buffer);
        }

        /// <summary>
        /// A shiny "ting" when a star slams into its socket. SoundManager raises the pitch for
        /// each star (1st, 2nd, 3rd), so the three stars sound like a rising little tune.
        /// </summary>
        public static AudioClip Star()
        {
            float[] buffer = NewBuffer(0.7f);
            AddTone(buffer, 0f, 0.02f, 0f, 0f, Wave.Noise, 0.12f);                       // the "thud" of landing
            AddTone(buffer, 0f, 0.18f, C5 * 0.5f, C5 * 0.45f, Wave.Sine, 0.30f, sharpness: 2f); // low body
            AddTone(buffer, 0.01f, 0.65f, C6, C6, Wave.Sine, 0.24f, sharpness: 2.2f);     // the bell
            AddTone(buffer, 0.01f, 0.40f, C6 * 2f, C6 * 2f, Wave.Sine, 0.08f, sharpness: 3f);
            AddTone(buffer, 0.01f, 0.25f, C6 * 3f, C6 * 3f, Wave.Sine, 0.04f, sharpness: 3f);
            return ToClip("Star", buffer);
        }

        /// <summary>Two quick, slightly anxious notes for "Only 3 moves left!".</summary>
        public static AudioClip Warning()
        {
            float[] buffer = NewBuffer(0.36f);
            AddTone(buffer, 0f, 0.13f, G5, G5, Wave.Triangle, 0.30f, sharpness: 1.2f);
            AddTone(buffer, 0.16f, 0.18f, E5, E5, Wave.Triangle, 0.30f, sharpness: 1.2f);
            return ToClip("Warning", buffer);
        }

        /// <summary>A soft "whoosh" (filtered noise) when the board reshuffles.</summary>
        public static AudioClip Shuffle()
        {
            const float duration = 0.45f;
            float[] buffer = NewBuffer(duration);
            float smoothed = 0f;
            for (int i = 0; i < buffer.Length; i++)
            {
                float progress = i / (float)buffer.Length;
                // Smoothing noise removes its harsh high frequencies (a "low-pass filter").
                // Opening the filter and closing it again makes the "whoosh" shape.
                float openness = Mathf.Lerp(0.02f, 0.25f, Mathf.Sin(progress * Mathf.PI));
                smoothed += openness * (NoiseSample() - smoothed);
                buffer[i] = smoothed * Mathf.Sin(progress * Mathf.PI) * 0.6f;
            }
            return ToClip("Shuffle", buffer);
        }

        // ------------------------------------------------------------------ building blocks

        static float[] NewBuffer(float seconds)
        {
            return new float[Mathf.CeilToInt(seconds * SampleRate)];
        }

        /// <summary>
        /// Adds one note to the buffer (mixing it with whatever is already there).
        /// The pitch can slide from freqStart to freqEnd.
        /// </summary>
        /// <param name="sharpness">How fast it fades: 1 = steady fade, 3 = short "pluck".</param>
        static void AddTone(float[] buffer, float startTime, float duration, float freqStart, float freqEnd,
            Wave wave, float volume, float sharpness = 1.5f)
        {
            const float attack = 0.005f; // 5 ms fade-in so the note doesn't start with a click
            int start = Mathf.RoundToInt(startTime * SampleRate);
            int length = Mathf.RoundToInt(duration * SampleRate);
            double phase = 0.0; // how many waves we've played so far

            for (int i = 0; i < length && start + i < buffer.Length; i++)
            {
                float time = i / (float)SampleRate;
                float progress = i / (float)length;

                // Move the phase forward by one sample's worth of wave. We add it up step by step
                // (instead of using sin(2π·f·t)) so the pitch can slide without glitches.
                float frequency = Mathf.Lerp(freqStart, freqEnd, progress);
                phase += frequency / SampleRate;

                float envelope = Mathf.Min(1f, time / attack) * Mathf.Pow(1f - progress, sharpness);
                buffer[start + i] += WaveSample(wave, phase) * envelope * volume;
            }
        }

        static float WaveSample(Wave wave, double phase)
        {
            float cycle = (float)(phase - System.Math.Floor(phase)); // 0..1 within the current wave
            switch (wave)
            {
                case Wave.Sine:     return Mathf.Sin(cycle * 2f * Mathf.PI);        // smooth, pure
                case Wave.Triangle: return 1f - 4f * Mathf.Abs(cycle - 0.5f);       // soft, like a flute
                case Wave.Square:   return cycle < 0.5f ? 1f : -1f;                 // buzzy, retro
                default:            return NoiseSample();                           // hiss
            }
        }

        static float NoiseSample()
        {
            return (float)(noise.NextDouble() * 2.0 - 1.0);
        }

        static AudioClip ToClip(string name, float[] buffer)
        {
            // Keep every sample between -1 and 1; going past that "clips" and sounds crunchy.
            for (int i = 0; i < buffer.Length; i++)
                buffer[i] = Mathf.Clamp(buffer[i], -1f, 1f);

            AudioClip clip = AudioClip.Create(name, buffer.Length, 1, SampleRate, false);
            clip.SetData(buffer, 0);
            return clip;
        }
    }
}
