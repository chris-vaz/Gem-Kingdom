using System;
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
    ///
    /// The board also ANNOUNCES what happens through C# events (SwapStarted, MatchesCleared...).
    /// It doesn't know or care who listens: sounds, screen shake and combo text all react
    /// to these events in their own scripts.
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
        [SerializeField] float hintDelay = 5f;

        [Header("Gravity")]
        [Tooltip("How fast falling gems speed up, in cells per second squared.")]
        [SerializeField] float gravity = 110f;
        [Tooltip("How much speed a gem keeps when it bounces (0 = no bounce, 1 = bounces forever).")]
        [SerializeField, Range(0f, 0.6f)] float bounciness = 0.25f;
        [Tooltip("The highest a landing gem may bounce, in cells.")]
        [SerializeField, Range(0f, 0.3f)] float maxBounceHeight = 0.12f;

        [Header("Scoring")]
        [SerializeField] int pointsPerGem = 10;
        [Tooltip("Extra points for each line of exactly 4 gems.")]
        [SerializeField] int bonusForLineOf4 = 60;
        [Tooltip("Extra points for each line of 5 or more gems.")]
        [SerializeField] int bonusForLineOf5 = 150;

        [Header("References")]
        [SerializeField] GameManager gameManager;

        Gem[,] grid;
        int colorCount = GemTypes.Count;
        Transform gemContainer;
        bool isBusy;
        float idleTimer;
        Gem hintGemA;
        Gem hintGemB;

        // ---- Events: other scripts subscribe to these to react (sounds, shake, combo text).

        /// <summary>The player swapped two gems (it might still turn out not to match).</summary>
        public event Action SwapStarted;
        /// <summary>The swap made no match, so the gems are swapping back.</summary>
        public event Action SwapRejected;
        /// <summary>Matched gems were just cleared. Fires once per cascade step.</summary>
        public event Action<MatchClearInfo> MatchesCleared;
        /// <summary>The board had no possible moves and was reshuffled.</summary>
        public event Action BoardShuffled;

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

        /// <summary>
        /// Clears everything and fills the board with a fresh, playable layout that uses the
        /// first "gemColors" gem types (the level decides: 4 colours is easier than 5).
        /// </summary>
        public void BuildBoard(int gemColors = GemTypes.Count)
        {
            ClearBoard();
            colorCount = Mathf.Clamp(gemColors, 3, GemTypes.Count);
            StartCoroutine(FillBoardRoutine());
        }

        /// <summary>Stops whatever the board was doing and removes every gem (e.g. going back to the menu).</summary>
        public void ClearBoard()
        {
            StopAllCoroutines();
            ClearHint();
            isBusy = false;

            foreach (Transform child in gemContainer)
                Destroy(child.gameObject);
            grid = new Gem[width, height];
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
        /// The recipe lives in BoardLayout, so the level bot's simulated board uses it too.
        /// </summary>
        GemType[,] GenerateStartingLayout()
        {
            return BoardLayout.Generate(width, height, colorCount, n => UnityEngine.Random.Range(0, n));
        }

        GemType RandomGemType() => (GemType)UnityEngine.Random.Range(0, colorCount);

        Gem SpawnGem(GemType type, int x, int y, Vector3 spawnPosition)
        {
            var go = new GameObject("Gem", typeof(SpriteRenderer), typeof(Gem));
            go.transform.SetParent(gemContainer, false);
            go.transform.position = spawnPosition;

            var gem = go.GetComponent<Gem>();
            gem.Init(type, new Vector2Int(x, y), gemScale * cellSize);
            grid[x, y] = gem;

            Vector3 target = CellToWorld(x, y);
            if (Vector3.Distance(spawnPosition, target) > 0.01f)
                DropGem(gem, target);

            return gem;
        }

        void CreateBoardBackground()
        {
            var background = new GameObject("BoardBackground").transform;
            background.SetParent(transform, false);

            var frame = new GameObject("Frame", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
            frame.transform.SetParent(background, false);
            frame.drawMode = SpriteDrawMode.Sliced;
            frame.sortingOrder = -5;

            // The gold-rimmed frame from the UI art (Assets/Resources/UI/board_frame.png).
            // If it's missing, fall back to a plain tinted rounded square.
            Sprite frameSprite = Resources.Load<Sprite>("UI/board_frame");
            if (frameSprite != null)
            {
                frame.sprite = frameSprite;
                frame.size = BoardWorldSize + Vector2.one * 0.56f;
            }
            else
            {
                frame.sprite = GemSpriteFactory.RoundedSquare;
                frame.size = BoardWorldSize + Vector2.one * 0.4f;
                frame.color = frameColor;
            }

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

            CreateGemMask();
        }

        /// <summary>
        /// A SpriteMask the size of the board. Gems are set to "visible inside mask" (see Gem.Init),
        /// so a new gem spawned above the board is invisible until it slides in past the top edge,
        /// as if it came out of the board instead of appearing in the air.
        ///
        /// How it works: the GPU has a "stencil buffer", a hidden layer of numbers with one
        /// number per pixel. The mask writes "1" wherever its sprite covers the screen, then each
        /// gem pixel is only drawn where the stencil says 1. That is CLIPPING with a STENCIL.
        /// The mask's sprite itself is never drawn.
        /// </summary>
        void CreateGemMask()
        {
            var mask = new GameObject("GemMask", typeof(SpriteMask)).GetComponent<SpriteMask>();
            mask.transform.SetParent(transform, false);

            // A plain 1x1 world-unit square, stretched to the board (plus a hair of margin so
            // bouncing or popping gems on the edge rows aren't shaved off).
            Texture2D white = Texture2D.whiteTexture;
            mask.sprite = Sprite.Create(white, new Rect(0, 0, white.width, white.height), new Vector2(0.5f, 0.5f), white.width);
            mask.transform.localScale = new Vector3(BoardWorldSize.x + 0.12f, BoardWorldSize.y + 0.12f, 1f);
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
            SwapStarted?.Invoke();
            yield return WaitForGemsToSettle();

            List<MatchLine> matches = MatchFinder.FindMatchLines(GetTypeGrid());
            if (matches.Count == 0)
            {
                // Not a valid move: swap back. This doesn't cost a move.
                SwapRejected?.Invoke();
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

            gemA.SlideTo(CellToWorld(b.x, b.y), swapDuration);
            gemB.SlideTo(CellToWorld(a.x, a.y), swapDuration);
        }

        // ------------------------------------------------------------------ matching, gravity, refill

        IEnumerator ResolveMatchesRoutine(List<MatchLine> lines)
        {
            int cascade = 0;

            while (lines.Count > 0)
            {
                cascade++;
                HashSet<Vector2Int> cells = MatchFinder.CellsOf(lines);

                // 1. Remove matched gems (and tell the GameManager what was collected).
                Vector3 center = Vector3.zero;
                foreach (Vector2Int cell in cells)
                {
                    center += CellToWorld(cell.x, cell.y);

                    Gem gem = grid[cell.x, cell.y];
                    if (gem == null)
                        continue;

                    gameManager.CollectGem(gem.Type, gem.transform.position);
                    gem.Pop();
                    grid[cell.x, cell.y] = null;
                }
                center /= cells.Count;

                // 2. Score it, then announce it so sounds, shake and combo text can react.
                int points = ScoreFor(lines, cells.Count, cascade);
                gameManager.AddScore(points);
                MatchesCleared?.Invoke(new MatchClearInfo(cascade, cells.Count, LongestLine(lines), points, center));
                yield return new WaitForSeconds(popDelay);

                // 3. Gravity + refill.
                CollapseAndRefill();
                yield return WaitForGemsToSettle();

                // 4. Did the falling gems create new matches?
                lines = MatchFinder.FindMatchLines(GetTypeGrid());
            }
        }

        /// <summary>
        /// Points for one cascade step: every gem is worth pointsPerGem, lines of 4 and 5
        /// earn a bonus, and the whole lot is multiplied by the cascade number, so chain
        /// reactions are worth more and more.
        /// </summary>
        int ScoreFor(List<MatchLine> lines, int gemCount, int cascade)
        {
            int points = gemCount * pointsPerGem;
            foreach (MatchLine line in lines)
            {
                if (line.Length >= 5)
                    points += bonusForLineOf5;
                else if (line.Length == 4)
                    points += bonusForLineOf4;
            }
            return points * cascade;
        }

        static int LongestLine(List<MatchLine> lines)
        {
            int longest = 0;
            foreach (MatchLine line in lines)
                longest = Mathf.Max(longest, line.Length);
            return longest;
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
                        DropGem(gem, CellToWorld(x, writeY));
                    }
                    writeY++;
                }

                // Everything from writeY upward is empty: spawn new gems above the board.
                int missing = height - writeY;
                for (int i = 0; i < missing; i++)
                {
                    int targetY = writeY + i;
                    Vector3 spawnPosition = CellToWorld(x, height + i);
                    SpawnGem(RandomGemType(), x, targetY, spawnPosition);
                }
            }
        }

        /// <summary>
        /// Let a gem fall to a position under gravity. The Inspector values are in "cells",
        /// so multiply by cellSize to get world units (then a bigger board still feels the same).
        /// </summary>
        void DropGem(Gem gem, Vector3 target)
        {
            gem.FallTo(target, gravity * cellSize, bounciness, maxBounceHeight * cellSize);
        }

        /// <summary>If no swap can make a match, throw the gems away and deal a new board.</summary>
        IEnumerator ShuffleIfStuckRoutine()
        {
            if (MatchFinder.HasPossibleMove(GetTypeGrid()))
                yield break;

            Debug.Log("No possible moves left - shuffling the board.");
            BoardShuffled?.Invoke();
            foreach (Gem gem in grid)
                if (gem != null)
                    gem.Pop(shatter: false);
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
