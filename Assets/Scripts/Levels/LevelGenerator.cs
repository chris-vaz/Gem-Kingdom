using System.Collections.Generic;
using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// Builds any level from just its number: Generate(1234) gives Level 1,234.
    ///
    /// This is how games with thousands of levels can ship without thousands of level files.
    /// A level is a RECIPE plus a SEED:
    ///   1. the level number picks the difficulty (a repeating "sawtooth" pattern);
    ///   2. the level number also seeds a SeededRandom, which picks the goals and move count;
    ///   3. the goal amounts come from numbers the LevelBot MEASURED, so "Hard" really is hard.
    /// Because the random numbers come from a seed, Level 37 is identical every time and on
    /// every phone, without being stored anywhere.
    ///
    /// ⚠️ Changing anything in here changes every level in the game (that's the price of
    /// generated levels). Bump Version when you do, and re-run the Level Lab
    /// (menu: Gem Kingdom → Level Lab) to check the difficulty numbers again.
    /// </summary>
    public static class LevelGenerator
    {
        public const int Version = 1;

        /// <summary>The "world seed". Change it and you get a completely different set of levels.</summary>
        const ulong WorldSeed = 0x47656D4B696E6764UL; // the letters "GemKingd" as a number

        // ------------------------------------------------------------ measured numbers

        /// <summary>
        /// How many goal gems the LevelBot collects per move on average, by
        /// [number of gem colours on the board - 4, number of goals - 1].
        /// Measured with Gem Kingdom → Level Lab → Measure Gems Per Move.
        /// </summary>
        static readonly float[,] GemsPerMove =
        {
            //  1 goal  2 goals  3 goals
            { 3.10f,  7.00f,  11.15f },   // 4 colours
            { 1.55f,  3.09f,   4.71f },   // 5 colours
        };

        /// <summary>
        /// How much of the bot's average haul a level asks for. Below 1 = the average game
        /// collects more than needed (easy); around 1 = a coin flip (hard).
        /// Tuned with Gem Kingdom → Level Lab → Sweep Levels.
        /// </summary>
        static float Tightness(LevelDifficulty difficulty)
        {
            switch (difficulty)
            {
                case LevelDifficulty.Easy:      return 0.70f;
                case LevelDifficulty.Medium:    return 0.85f;
                case LevelDifficulty.Hard:      return 1.05f;
                default:                        return 1.17f; // SuperHard
            }
        }

        /// <summary>
        /// More goals = harder than the total suggests, because EVERY goal must be finished:
        /// one unlucky colour is enough to lose. So levels with more goals ask for a bit less.
        /// (Found by the Level Lab: same tightness, 3-goal levels were won far less often.)
        /// </summary>
        static readonly float[] GoalCountFactor = { 1.00f, 0.94f, 0.88f };

        // ------------------------------------------------------------ difficulty curve

        /// <summary>
        /// The difficulty pattern, repeating every 10 levels (a "sawtooth"):
        ///
        ///   position:  1  2  3  4  5  6  7  8  9  10
        ///   tier:      E  M  M  E  H  E  M  M  M  H     (every 20th level from 40 on: SUPER HARD)
        ///
        /// Tension rises, peaks on a hard level, then an easy "breather" level follows, so the
        /// player gets a quick win and the relief that comes with it. The first levels are
        /// all easy: new players need to feel clever before they feel challenged.
        /// </summary>
        public static LevelDifficulty DifficultyFor(int levelNumber)
        {
            if (levelNumber <= 4)
                return LevelDifficulty.Easy;
            if (levelNumber < 10)
                return levelNumber == 7 || levelNumber == 8 ? LevelDifficulty.Medium : LevelDifficulty.Easy;
            if (levelNumber >= 40 && levelNumber % 20 == 0)
                return LevelDifficulty.SuperHard;

            switch (levelNumber % 10)
            {
                case 1:
                case 4:
                case 6:
                    return LevelDifficulty.Easy;
                case 5:
                case 0:
                    return LevelDifficulty.Hard;
                default:
                    return LevelDifficulty.Medium;
            }
        }

        // ------------------------------------------------------------ generation

        public static LevelConfig Generate(int levelNumber)
        {
            levelNumber = Mathf.Max(1, levelNumber);

            // Every level gets its own random stream, derived from the world seed and its number.
            var rng = new SeededRandom(SeededRandom.Mix(WorldSeed, (ulong)levelNumber));
            LevelDifficulty difficulty = DifficultyFor(levelNumber);

            var level = new LevelConfig
            {
                levelNumber = levelNumber,
                levelName = $"Level {levelNumber}",
                difficulty = difficulty,
                // The first three levels use only 4 colours: lots of matches and cascades,
                // so beginners see the fun stuff straight away.
                gemColors = levelNumber <= 3 ? 4 : GemTypes.Count,
                moves = MovesFor(difficulty, rng),
            };

            int goalCount = GoalCountFor(levelNumber, difficulty, rng);
            List<GemType> goalTypes = PickGemTypes(goalCount, level.gemColors, rng);

            // Total gems to ask for = moves × what the bot collects per move × tightness.
            float perMove = GemsPerMove[level.gemColors - 4, goalCount - 1];
            float total = level.moves * perMove * Tightness(difficulty) * GoalCountFactor[goalCount - 1];

            // Split the total between the goals, a little unevenly so levels feel different.
            var weights = new float[goalCount];
            float weightSum = 0f;
            for (int i = 0; i < goalCount; i++)
            {
                weights[i] = 0.85f + 0.3f * rng.Value();
                weightSum += weights[i];
            }
            for (int i = 0; i < goalCount; i++)
                level.objectives.Add(new GemObjective(goalTypes[i], NiceAmount(total * weights[i] / weightSum)));

            return level;
        }

        static int MovesFor(LevelDifficulty difficulty, SeededRandom rng)
        {
            switch (difficulty)
            {
                case LevelDifficulty.Easy:   return rng.Range(22, 26);
                case LevelDifficulty.Medium: return rng.Range(20, 25);
                case LevelDifficulty.Hard:   return rng.Range(19, 24);
                default:                     return rng.Range(20, 24);
            }
        }

        static int GoalCountFor(int levelNumber, LevelDifficulty difficulty, SeededRandom rng)
        {
            if (levelNumber == 1)
                return 1; // the very first level teaches one thing: "collect these"
            if (levelNumber <= 6)
                return rng.Range(1, 2);

            switch (difficulty)
            {
                case LevelDifficulty.Easy:   return rng.Range(1, 2);
                case LevelDifficulty.Medium: return rng.Chance(0.25f) ? 3 : 2;
                case LevelDifficulty.Hard:   return rng.Range(2, 3);
                default:                     return 3;
            }
        }

        /// <summary>Picks "count" different gem types from the colours on the board.</summary>
        static List<GemType> PickGemTypes(int count, int colors, SeededRandom rng)
        {
            var types = new List<GemType>();
            for (int i = 0; i < colors; i++)
                types.Add((GemType)i);

            // Fisher-Yates shuffle: the fair way to shuffle a list.
            for (int i = types.Count - 1; i > 0; i--)
            {
                int j = rng.Below(i + 1);
                (types[i], types[j]) = (types[j], types[i]);
            }
            return types.GetRange(0, count);
        }

        /// <summary>
        /// Big numbers are rounded to a multiple of 5 so they look hand-picked (43 → 45).
        /// Smaller ones are kept exact: rounding 23 to 25 would make the level 9% harder.
        /// </summary>
        static int NiceAmount(float value)
        {
            int amount = Mathf.Max(6, Mathf.RoundToInt(value));
            return amount >= 40 ? Mathf.RoundToInt(amount / 5f) * 5 : amount;
        }
    }
}
