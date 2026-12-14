using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// Owns the board: creates it, swaps gems, removes matches, applies gravity and refills.
    ///
    /// The grid array (Gem[,]) is the single source of truth for what is where.
    /// The gems' GameObjects only display that state and animate towards it.
    ///
    /// The main game loop after a player swap:
    ///   1. swap two gems
    ///   2. no match?  -> swap back
    ///   3. match!     -> remove matched gems, let gems above fall, spawn new ones at the top
    ///   4. new matches formed by falling gems (cascades)? -> repeat step 3
    ///   5. no possible moves left? -> shuffle the board
    /// </summary>
    public class BoardManager : MonoBehaviour
    {
        [Header("Board size")]
        [SerializeField] int width = 8;
        [SerializeField] int height = 8;
        [SerializeField] float cellSize = 1f;
        [SerializeField, Range(0.5f, 1f)] float gemScale = 0.86f;

        [Header("Colours")]
        [SerializeField] Color frameColor = new Color(0.10f, 0.08f, 0.22f, 0.85f);
        [SerializeField] Color cellColorA = new Color(0.27f, 0.23f, 0.47f);
        [SerializeField] Color cellColorB = new Color(0.23f, 0.19f, 0.41f);

        [Header("Timing (seconds)")]
        [SerializeField] float swapDuration = 0.15f;
        [SerializeField] float popDelay = 0.2f;
        [SerializeField] float fallTimePerCell = 0.12f;
        [SerializeField] float hintDelay = 5f;

        [Header("Scoring")]
        [SerializeField] int pointsPerGem = 10;

        [Header("References")]
        [SerializeField] GameManager gameManager;

        Gem[,] grid;
        Transform gemContainer;
        bool isBusy;
        float idleTimer;
        Gem hintGemA;
        Gem hintGemB;

        public int Width => width;
        public int Height => height;
        public Vector2 BoardWorldSize => new Vector2(width * cellSize, height * cellSize);

        /// <summary>True when the player is allowed to touch the board.</summary>
        public bool CanAcceptInput => !isBusy && gameManager != null && gameManager.IsPlaying;

        // ------------------------------------------------------------------ setup

        void Awake()
        {
            if (gameManager == null)
                gameManager = FindAnyObjectByType<GameManager>();

            grid = new Gem[width, height];
            CreateBoardBackground();

            gemContainer = new GameObject("Gems").transform;
            gemContainer.SetParent(transform, false);
        }

        /// <summary>Clears everything and fills the board with a fresh, playable layout.</summary>
        public void BuildBoard()
        {
            StopAllCoroutines();
            ClearHint();

            foreach (Transform child in gemContainer)
                Destroy(child.gameObject);
            grid = new Gem[width, height];

            StartCoroutine(FillBoardRoutine());
        }

        IEnumerator FillBoardRoutine()
        {
            isBusy = true;

            GemType[,] layout = GenerateStartingLayout();
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    // Start each gem above the board so the whole board "rains" in.
                    Vector3 spawnPosition = CellToWorld(x, y + height + 1);
                    SpawnGem(layout[x, y], x, y, spawnPosition);
                }
            }

            yield return WaitForGemsToSettle();
            isBusy = false;
            idleTimer = 0f;
        }

        /// <summary>
        /// Random layout with NO ready-made matches, but at least one possible move.
        /// </summary>
        GemType[,] GenerateStartingLayout()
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
                            type = GemTypes.Random();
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

        Gem SpawnGem(GemType type, int x, int y, Vector3 spawnPosition)
        {
            var go = new GameObject("Gem", typeof(SpriteRenderer), typeof(Gem));
            go.transform.SetParent(gemContainer, false);
            go.transform.position = spawnPosition;

            var gem = go.GetComponent<Gem>();
            gem.Init(type, new Vector2Int(x, y), gemScale * cellSize);
            grid[x, y] = gem;

            Vector3 target = CellToWorld(x, y);
            float distance = Vector3.Distance(spawnPosition, target) / cellSize;
            if (distance > 0.01f)
                gem.MoveTo(target, FallDuration(distance), accelerate: true);

            return gem;
        }

        void CreateBoardBackground()
        {
            var background = new GameObject("BoardBackground").transform;
            background.SetParent(transform, false);

            var frame = new GameObject("Frame", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
            frame.transform.SetParent(background, false);
            frame.sprite = GemSpriteFactory.RoundedSquare;
            frame.drawMode = SpriteDrawMode.Sliced;
            frame.size = BoardWorldSize + Vector2.one * 0.4f;
            frame.color = frameColor;
            frame.sortingOrder = -5;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    var cell = new GameObject($"Cell ({x},{y})", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
                    cell.transform.SetParent(background, false);
                    cell.transform.position = CellToWorld(x, y);
                    cell.sprite = GemSpriteFactory.RoundedSquare;
                    cell.drawMode = SpriteDrawMode.Sliced;
                    cell.size = Vector2.one * (cellSize * 0.94f);
                    cell.color = (x + y) % 2 == 0 ? cellColorA : cellColorB;
                    cell.sortingOrder = -4;
                }
            }
        }

        // ------------------------------------------------------------------ coordinates

        /// <summary>Converts a grid cell to a world position (the board is centred on this object).</summary>
        public Vector3 CellToWorld(int x, int y)
        {
            var offset = new Vector3((x - (width - 1) / 2f) * cellSize, (y - (height - 1) / 2f) * cellSize, 0f);
            return transform.position + offset;
        }

        /// <summary>Converts a world position (e.g. a mouse click) to a grid cell.</summary>
        public bool TryWorldToCell(Vector3 worldPosition, out Vector2Int cell)
        {
            Vector3 local = (worldPosition - transform.position) / cellSize;
            cell = new Vector2Int(
                Mathf.RoundToInt(local.x + (width - 1) / 2f),
                Mathf.RoundToInt(local.y + (height - 1) / 2f));
            return IsInside(cell);
        }

        public bool IsInside(Vector2Int cell)
        {
            return cell.x >= 0 && cell.x < width && cell.y >= 0 && cell.y < height;
        }

        public void SetSelected(Vector2Int cell, bool selected)
        {
            if (IsInside(cell) && grid[cell.x, cell.y] != null)
                grid[cell.x, cell.y].SetSelected(selected);
        }

        // ------------------------------------------------------------------ swapping

        /// <summary>Called by the InputHandler when the player wants to swap two cells.</summary>
        public bool TrySwap(Vector2Int a, Vector2Int b)
        {
            if (!CanAcceptInput || !IsInside(a) || !IsInside(b))
                return false;

            bool areNeighbours = Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y) == 1;
            if (!areNeighbours || grid[a.x, a.y] == null || grid[b.x, b.y] == null)
                return false;

            StartCoroutine(SwapRoutine(a, b));
            return true;
        }

        IEnumerator SwapRoutine(Vector2Int a, Vector2Int b)
        {
            isBusy = true;
            ClearHint();

            SwapGems(a, b);
            yield return WaitForGemsToSettle();

            HashSet<Vector2Int> matches = MatchFinder.FindMatches(GetTypeGrid());
            if (matches.Count == 0)
            {
                // Not a valid move: swap back. This doesn't cost a move.
                SwapGems(a, b);
                yield return WaitForGemsToSettle();
                isBusy = false;
                yield break;
            }

            gameManager.UseMove();
            yield return ResolveMatchesRoutine(matches);
            yield return ShuffleIfStuckRoutine();

            isBusy = false;
            idleTimer = 0f;
            gameManager.OnBoardSettled();
        }

        /// <summary>Swaps two gems in the grid array and animates them to their new cells.</summary>
        void SwapGems(Vector2Int a, Vector2Int b)
        {
            Gem gemA = grid[a.x, a.y];
            Gem gemB = grid[b.x, b.y];

            grid[a.x, a.y] = gemB;
            grid[b.x, b.y] = gemA;

            gemA.GridPosition = b;
            gemB.GridPosition = a;

            gemA.MoveTo(CellToWorld(b.x, b.y), swapDuration, accelerate: false);
            gemB.MoveTo(CellToWorld(a.x, a.y), swapDuration, accelerate: false);
        }

        // ------------------------------------------------------------------ matching, gravity, refill

        IEnumerator ResolveMatchesRoutine(HashSet<Vector2Int> matches)
        {
            int cascade = 0;

            while (matches.Count > 0)
            {
                cascade++;

                // 1. Remove matched gems (and tell the GameManager what was collected).
                foreach (Vector2Int cell in matches)
                {
                    Gem gem = grid[cell.x, cell.y];
                    if (gem == null)
                        continue;

                    gameManager.CollectGem(gem.Type);
                    gem.Pop();
                    grid[cell.x, cell.y] = null;
                }

                // Chain reactions ("cascades") are worth more points.
                gameManager.AddScore(matches.Count * pointsPerGem * cascade);
                yield return new WaitForSeconds(popDelay);

                // 2. Gravity + refill.
                CollapseAndRefill();
                yield return WaitForGemsToSettle();

                // 3. Did the falling gems create new matches?
                matches = MatchFinder.FindMatches(GetTypeGrid());
            }
        }

        /// <summary>
        /// For every column: slide gems down into empty cells, then create new gems above
        /// the board to fill the empty cells left at the top.
        /// </summary>
        void CollapseAndRefill()
        {
            for (int x = 0; x < width; x++)
            {
                // "writeY" is the lowest cell in this column that still needs a gem.
                int writeY = 0;
                for (int y = 0; y < height; y++)
                {
                    Gem gem = grid[x, y];
                    if (gem == null)
                        continue;

                    if (y != writeY)
                    {
                        grid[x, writeY] = gem;
                        grid[x, y] = null;
                        gem.GridPosition = new Vector2Int(x, writeY);
                        gem.MoveTo(CellToWorld(x, writeY), FallDuration(y - writeY), accelerate: true);
                    }
                    writeY++;
                }

                // Everything from writeY upward is empty: spawn new gems above the board.
                int missing = height - writeY;
                for (int i = 0; i < missing; i++)
                {
                    int targetY = writeY + i;
                    Vector3 spawnPosition = CellToWorld(x, height + i);
                    SpawnGem(GemTypes.Random(), x, targetY, spawnPosition);
                }
            }
        }

        float FallDuration(float cells)
        {
            // Square root so long falls feel faster, like real gravity.
            return Mathf.Sqrt(Mathf.Max(cells, 0.1f)) * fallTimePerCell;
        }

        /// <summary>If no swap can make a match, throw the gems away and deal a new board.</summary>
        IEnumerator ShuffleIfStuckRoutine()
        {
            if (MatchFinder.HasPossibleMove(GetTypeGrid()))
                yield break;

            Debug.Log("No possible moves left - shuffling the board.");
            foreach (Gem gem in grid)
                if (gem != null)
                    gem.Pop();
            grid = new Gem[width, height];
            yield return new WaitForSeconds(0.4f);

            GemType[,] layout = GenerateStartingLayout();
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                    SpawnGem(layout[x, y], x, y, CellToWorld(x, y + height + 1));

            yield return WaitForGemsToSettle();
        }

        // ------------------------------------------------------------------ helpers

        /// <summary>Builds the plain "logical" board used by MatchFinder.</summary>
        GemType[,] GetTypeGrid()
        {
            var types = new GemType[width, height];
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                    types[x, y] = grid[x, y] != null ? grid[x, y].Type : GemType.None;
            return types;
        }

        IEnumerator WaitForGemsToSettle()
        {
            while (AnyGemMoving())
                yield return null; // wait one frame
        }

        bool AnyGemMoving()
        {
            foreach (Gem gem in grid)
                if (gem != null && gem.IsMoving)
                    return true;
            return false;
        }

        // ------------------------------------------------------------------ hints

        void Update()
        {
            if (!CanAcceptInput)
            {
                idleTimer = 0f;
                return;
            }

            idleTimer += Time.deltaTime;
            if (idleTimer >= hintDelay && hintGemA == null)
                ShowHint();
        }

        /// <summary>Call when the player does something, so the hint timer starts over.</summary>
        public void ResetIdleTimer()
        {
            idleTimer = 0f;
            ClearHint();
        }

        void ShowHint()
        {
            if (!MatchFinder.TryFindPossibleMove(GetTypeGrid(), out Vector2Int a, out Vector2Int b))
                return;

            hintGemA = grid[a.x, a.y];
            hintGemB = grid[b.x, b.y];
            hintGemA.SetHint(true);
            hintGemB.SetHint(true);
        }

        void ClearHint()
        {
            if (hintGemA != null) hintGemA.SetHint(false);
            if (hintGemB != null) hintGemB.SetHint(false);
            hintGemA = null;
            hintGemB = null;
        }
    }
}
