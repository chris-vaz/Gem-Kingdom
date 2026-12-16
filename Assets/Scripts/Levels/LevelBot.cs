using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// An automatic player that plays a level on the BoardSimulator, so we can MEASURE how
    /// hard a level is instead of guessing. Big match-3 studios test every level with bots
    /// like this before players ever see it.
    ///
    /// This bot is "greedy": every turn it looks at all valid moves and picks the one that
    /// clears the most gems the level still needs right now. It never plans ahead, so it plays
    /// roughly like a casual player. A careful human usually does a bit better.
    ///
    /// Play the same level many times with different seeds and you get a WIN RATE:
    /// "the bot beats level 37 in 48 out of 100 games" = 48%. That number is the level's
    /// measured difficulty.
    /// </summary>
    public static class LevelBot
    {
        public const int BoardWidth = 8;
        public const int BoardHeight = 8;

        public readonly struct Result
        {
            public readonly bool Won;
            public readonly int MovesLeft;
            /// <summary>How many gems the goals still needed were collected.</summary>
            public readonly int GoalGemsCollected;

            public Result(bool won, int movesLeft, int goalGemsCollected)
            {
                Won = won;
                MovesLeft = movesLeft;
                GoalGemsCollected = goalGemsCollected;
            }
        }

        /// <summary>Plays one game of a level. The same seed always plays the same game.</summary>
        public static Result Play(LevelConfig level, ulong seed)
        {
            var rng = new SeededRandom(seed);
            var sim = new BoardSimulator(BoardWidth, BoardHeight, level.gemColors, rng);

            // How many of each gem type the level still needs.
            var needed = new int[GemTypes.Count];
            foreach (GemObjective objective in level.objectives)
                needed[(int)objective.gemType] += objective.amount;

            var collected = new int[GemTypes.Count];
            int goalGems = 0;
            for (int move = 0; move < level.moves; move++)
            {
                var moves = sim.ValidMoves();
                if (moves.Count == 0)
                    break; // can't happen (the simulator shuffles), but never loop forever

                // Score every move: needed gems count a lot, other gems a little,
                // and a tiny random amount breaks ties so the bot isn't predictable.
                int best = 0;
                float bestScore = float.MinValue;
                for (int i = 0; i < moves.Count; i++)
                {
                    float score = rng.Value() * 0.5f;
                    foreach (Vector2Int cell in sim.PreviewFirstClear(moves[i].a, moves[i].b))
                        score += needed[(int)sim.Grid[cell.x, cell.y]] > 0 ? 10f : 1f;
                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = i;
                    }
                }

                System.Array.Clear(collected, 0, collected.Length);
                sim.ApplyMove(moves[best].a, moves[best].b, collected);

                bool done = true;
                for (int t = 0; t < needed.Length; t++)
                {
                    goalGems += Mathf.Min(needed[t], collected[t]);
                    needed[t] = Mathf.Max(0, needed[t] - collected[t]);
                    if (needed[t] > 0)
                        done = false;
                }
                if (done)
                    return new Result(true, level.moves - move - 1, goalGems);
            }

            return new Result(false, 0, goalGems);
        }

        /// <summary>Plays a level "games" times and returns the fraction won (0..1).</summary>
        public static float WinRate(LevelConfig level, int games, ulong seed = 1)
        {
            int wins = 0;
            for (int i = 0; i < games; i++)
                if (Play(level, SeededRandom.Mix(seed, (ulong)i)).Won)
                    wins++;
            return games > 0 ? wins / (float)games : 0f;
        }
    }
}
