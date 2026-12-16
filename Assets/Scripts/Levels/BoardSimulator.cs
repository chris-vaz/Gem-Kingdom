using System.Collections.Generic;
using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// A copy of the board's RULES with no graphics, no animation and no waiting: just a
    /// GemType[,] array. A move that takes the real board a second or two to animate takes
    /// the simulator a few microseconds, so a bot can play thousands of games in seconds.
    ///
    /// It follows the same steps as BoardManager: swap, clear matches, gravity, refill,
    /// repeat while cascades happen, and shuffle when no moves are left.
    /// (If you change the rules in BoardManager, change them here too, or the bot will be
    /// measuring a different game!)
    /// </summary>
    public class BoardSimulator
    {
        readonly int width;
        readonly int height;
        readonly int colors;
        readonly SeededRandom rng;

        public GemType[,] Grid { get; private set; }

        public BoardSimulator(int width, int height, int colors, SeededRandom rng)
        {
            this.width = width;
            this.height = height;
            this.colors = colors;
            this.rng = rng;
            Grid = BoardLayout.Generate(width, height, colors, rng.Below);
        }

        /// <summary>Every swap of two neighbours that would make a match.</summary>
        public List<(Vector2Int a, Vector2Int b)> ValidMoves()
        {
            var moves = new List<(Vector2Int, Vector2Int)>();
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (x + 1 < width && SwapMakesMatch(x, y, x + 1, y))
                        moves.Add((new Vector2Int(x, y), new Vector2Int(x + 1, y)));
                    if (y + 1 < height && SwapMakesMatch(x, y, x, y + 1))
                        moves.Add((new Vector2Int(x, y), new Vector2Int(x, y + 1)));
                }
            }
            return moves;
        }

        bool SwapMakesMatch(int x1, int y1, int x2, int y2)
        {
            Swap(x1, y1, x2, y2);
            bool match = MatchFinder.HasMatchAt(Grid, x1, y1) || MatchFinder.HasMatchAt(Grid, x2, y2);
            Swap(x1, y1, x2, y2);
            return match;
        }

        /// <summary>
        /// The gems a move would clear straight away (not counting cascades, which nobody can
        /// predict because the new gems are random). Used by the bot to compare moves.
        /// </summary>
        public HashSet<Vector2Int> PreviewFirstClear(Vector2Int a, Vector2Int b)
        {
            Swap(a.x, a.y, b.x, b.y);
            HashSet<Vector2Int> cells = MatchFinder.FindMatches(Grid);
            Swap(a.x, a.y, b.x, b.y);
            return cells;
        }

        /// <summary>
        /// Plays a move to the end, including every cascade. Adds the cleared gems of each
        /// type to "collected" (indexed by (int)GemType). Returns how many cascade steps ran.
        /// </summary>
        public int ApplyMove(Vector2Int a, Vector2Int b, int[] collected)
        {
            Swap(a.x, a.y, b.x, b.y);

            int cascade = 0;
            List<MatchLine> lines = MatchFinder.FindMatchLines(Grid);
            while (lines.Count > 0)
            {
                cascade++;
                foreach (Vector2Int cell in MatchFinder.CellsOf(lines))
                {
                    collected[(int)Grid[cell.x, cell.y]]++;
                    Grid[cell.x, cell.y] = GemType.None;
                }
                CollapseAndRefill();
                lines = MatchFinder.FindMatchLines(Grid);
            }

            if (!MatchFinder.HasPossibleMove(Grid))
                Grid = BoardLayout.Generate(width, height, colors, rng.Below); // same as the real shuffle

            return cascade;
        }

        void CollapseAndRefill()
        {
            for (int x = 0; x < width; x++)
            {
                int writeY = 0;
                for (int y = 0; y < height; y++)
                {
                    GemType type = Grid[x, y];
                    if (type == GemType.None)
                        continue;
                    Grid[x, writeY] = type;
                    writeY++;
                }
                for (int y = writeY; y < height; y++)
                    Grid[x, y] = (GemType)rng.Below(colors);
            }
        }

        void Swap(int x1, int y1, int x2, int y2)
        {
            GemType temp = Grid[x1, y1];
            Grid[x1, y1] = Grid[x2, y2];
            Grid[x2, y2] = temp;
        }
    }
}
