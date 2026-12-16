using System;

namespace GemKingdom
{
    /// <summary>
    /// Creates starting boards. It's shared by the real board (BoardManager) and the level
    /// bot's simulated board (BoardSimulator), so the bot plays on exactly the same kind of
    /// boards that players get.
    ///
    /// "randomBelow" is a function that returns a random number from 0 to n-1. The real game
    /// passes UnityEngine.Random; the bot passes a SeededRandom so its runs can be replayed.
    /// </summary>
    public static class BoardLayout
    {
        /// <summary>
        /// Random layout with NO ready-made matches, but at least one possible move.
        /// Only the first "colors" gem types are used (4 colours = easier, more cascades).
        /// </summary>
        public static GemType[,] Generate(int width, int height, int colors, Func<int, int> randomBelow)
        {
            var layout = new GemType[width, height];

            for (int attempt = 0; attempt < 100; attempt++)
            {
                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < height; y++)
                    {
                        GemType type;
                        do
                        {
                            type = (GemType)randomBelow(colors);
                        }
                        while (WouldMakeMatch(layout, x, y, type));
                        layout[x, y] = type;
                    }
                }

                if (MatchFinder.HasPossibleMove(layout))
                    break;
            }

            return layout;
        }

        /// <summary>
        /// While generating left-to-right / bottom-to-top, only the two cells to the left and
        /// the two cells below have been filled, so those are the only ones we need to check.
        /// </summary>
        static bool WouldMakeMatch(GemType[,] layout, int x, int y, GemType type)
        {
            bool leftMatch = x >= 2 && layout[x - 1, y] == type && layout[x - 2, y] == type;
            bool downMatch = y >= 2 && layout[x, y - 1] == type && layout[x, y - 2] == type;
            return leftMatch || downMatch;
        }
    }
}
