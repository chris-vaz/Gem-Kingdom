namespace GemKingdom
{
    /// <summary>
    /// A tiny random number generator whose numbers we fully control.
    ///
    /// The same seed ALWAYS gives the same sequence of numbers, on every device and every
    /// Unity version. That's called being "deterministic", and it's the secret behind
    /// games with millions of levels: a level isn't stored anywhere, it is re-created from
    /// its level number every time you play it. Level 1,234 looks the same for everyone.
    ///
    /// Why not UnityEngine.Random? It's one shared generator for the whole game, so any
    /// other script that rolls a number (shards, sounds...) would change our levels.
    /// And System.Random's algorithm may change between .NET versions.
    ///
    /// The algorithm is SplitMix64: add a big constant, then scramble the bits with
    /// shifts and multiplications. It's short, fast and good enough for games.
    /// (From the procedural-gen skill, "A PRNG whose sequence you own".)
    /// </summary>
    public class SeededRandom
    {
        ulong state;

        public SeededRandom(ulong seed)
        {
            state = seed;
        }

        /// <summary>The next raw 64-bit random number.</summary>
        public ulong NextULong()
        {
            // "unchecked" lets the numbers wrap around when they overflow, on purpose.
            unchecked
            {
                state += 0x9E3779B97F4A7C15UL;
                ulong z = state;
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }

        /// <summary>A whole number from 0 up to (but not including) n.</summary>
        public int Below(int n)
        {
            if (n <= 1)
                return 0;

            // Throw away the few values at the very top that would make small numbers
            // slightly more likely than big ones ("modulo bias").
            ulong range = (ulong)n;
            ulong limit = ulong.MaxValue - ulong.MaxValue % range;
            ulong x;
            do
            {
                x = NextULong();
            }
            while (x >= limit);
            return (int)(x % range);
        }

        /// <summary>A whole number from min up to and including max.</summary>
        public int Range(int min, int maxInclusive)
        {
            return min + Below(maxInclusive - min + 1);
        }

        /// <summary>A fraction from 0 (included) to 1 (not included).</summary>
        public float Value()
        {
            // Use the top 24 bits: exactly the precision a float can hold.
            return (NextULong() >> 40) / (float)(1 << 24);
        }

        /// <summary>True with the given probability (0.25 = one time in four).</summary>
        public bool Chance(float probability)
        {
            return Value() < probability;
        }

        /// <summary>
        /// Combines two numbers into a new, well-scrambled seed. Used to give every level
        /// its own independent stream: Mix(worldSeed, levelNumber).
        /// </summary>
        public static ulong Mix(ulong a, ulong b)
        {
            unchecked
            {
                var rng = new SeededRandom(a ^ (b * 0xD1B54A32D192ED03UL));
                return rng.NextULong();
            }
        }
    }
}
