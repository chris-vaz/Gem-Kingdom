using System.Collections.Generic;
using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// Pure match-3 logic. It works only on a GemType[,] array (the "logical board"),
    /// never on GameObjects. That makes it easy to read, test and extend (e.g. boosters).
    ///
    /// Coordinates: grid[x, y] where x goes left -> right and y goes bottom -> top.
    /// </summary>
    public static class MatchFinder
    {
        /// <summary>
        /// Finds every straight line of 3+ equal gems, and how long each line is.
        /// An L or T shape shows up as two lines that share a corner cell.
        /// </summary>
        public static List<MatchLine> FindMatchLines(GemType[,] grid)
        {
            int width = grid.GetLength(0);
            int height = grid.GetLength(1);
            var lines = new List<MatchLine>();

            // Horizontal lines: walk each row and measure "runs" of the same type.
            for (int y = 0; y < height; y++)
            {
                int x = 0;
                while (x < width)
                {
                    GemType type = grid[x, y];
                    int run = 1;
                    while (x + run < width && grid[x + run, y] == type)
                        run++;

                    if (type != GemType.None && run >= 3)
                        lines.Add(new MatchLine(type, new Vector2Int(x, y), run, isHorizontal: true));

                    x += run;
                }
            }

            // Vertical lines: same idea, walking up each column.
            for (int x = 0; x < width; x++)
            {
                int y = 0;
                while (y < height)
                {
                    GemType type = grid[x, y];
                    int run = 1;
                    while (y + run < height && grid[x, y + run] == type)
                        run++;

                    if (type != GemType.None && run >= 3)
                        lines.Add(new MatchLine(type, new Vector2Int(x, y), run, isHorizontal: false));

                    y += run;
                }
            }

            return lines;
        }

        /// <summary>
        /// Every cell that is part of at least one match line. A HashSet stores each cell
        /// once, so the corner of an L-shape isn't counted twice.
        /// </summary>
        public static HashSet<Vector2Int> CellsOf(List<MatchLine> lines)
        {
            var cells = new HashSet<Vector2Int>();
            foreach (MatchLine line in lines)
                for (int i = 0; i < line.Length; i++)
                    cells.Add(line.CellAt(i));
            return cells;
        }

        /// <summary>Finds every cell that is part of a horizontal or vertical line of 3+ equal gems.</summary>
        public static HashSet<Vector2Int> FindMatches(GemType[,] grid)
        {
            return CellsOf(FindMatchLines(grid));
        }

        /// <summary>Is the gem at (x, y) part of a line of 3+?</summary>
        public static bool HasMatchAt(GemType[,] grid, int x, int y)
        {
            GemType type = grid[x, y];
            if (type == GemType.None)
                return false;

            int width = grid.GetLength(0);
            int height = grid.GetLength(1);

            int horizontal = 1;
            for (int i = x - 1; i >= 0 && grid[i, y] == type; i--) horizontal++;
            for (int i = x + 1; i < width && grid[i, y] == type; i++) horizontal++;
            if (horizontal >= 3)
                return true;

            int vertical = 1;
            for (int i = y - 1; i >= 0 && grid[x, i] == type; i--) vertical++;
            for (int i = y + 1; i < height && grid[x, i] == type; i++) vertical++;
            return vertical >= 3;
        }

        /// <summary>
        /// Looks for any swap of two neighbours that would make a match.
        /// Used for hints and to detect when the board is stuck and needs a shuffle.
        /// </summary>
        public static bool TryFindPossibleMove(GemType[,] grid, out Vector2Int a, out Vector2Int b)
        {
            int width = grid.GetLength(0);
            int height = grid.GetLength(1);
            Vector2Int[] directions = { Vector2Int.right, Vector2Int.up };

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    foreach (Vector2Int dir in directions)
                    {
                        int nx = x + dir.x;
                        int ny = y + dir.y;
                        if (nx >= width || ny >= height)
                            continue;

                        // Try the swap, check, then swap back.
                        Swap(grid, x, y, nx, ny);
                        bool makesMatch = HasMatchAt(grid, x, y) || HasMatchAt(grid, nx, ny);
                        Swap(grid, x, y, nx, ny);

                        if (makesMatch)
                        {
                            a = new Vector2Int(x, y);
                            b = new Vector2Int(nx, ny);
                            return true;
                        }
                    }
                }
            }

            a = b = default;
            return false;
        }

        public static bool HasPossibleMove(GemType[,] grid)
        {
            return TryFindPossibleMove(grid, out _, out _);
        }

        static void Swap(GemType[,] grid, int x1, int y1, int x2, int y2)
        {
            GemType temp = grid[x1, y1];
            grid[x1, y1] = grid[x2, y2];
            grid[x2, y2] = temp;
        }
    }

    /// <summary>
    /// One straight line of 3 or more equal gems. A "struct" is a small value type:
    /// it's copied around like a number instead of being shared like a class.
    /// </summary>
    public readonly struct MatchLine
    {
        public readonly GemType Type;
        public readonly Vector2Int Start;   // the bottom or left-most cell
        public readonly int Length;         // 3, 4, 5...
        public readonly bool IsHorizontal;

        public MatchLine(GemType type, Vector2Int start, int length, bool isHorizontal)
        {
            Type = type;
            Start = start;
            Length = length;
            IsHorizontal = isHorizontal;
        }

        /// <summary>The i-th cell of the line, counting from Start.</summary>
        public Vector2Int CellAt(int i)
        {
            return IsHorizontal ? new Vector2Int(Start.x + i, Start.y) : new Vector2Int(Start.x, Start.y + i);
        }
    }
}
