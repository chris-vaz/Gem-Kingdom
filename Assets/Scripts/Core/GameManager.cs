using System;
using System.Collections.Generic;
using UnityEngine;

namespace GemKingdom
{
    public enum GameState
    {
        Menu,        // on the title screen (listed first, so it's the default value)
        LevelIntro,  // the "Level 12 / collect these gems" popup is showing; the board can't be touched yet
        Playing,
        Won,
        Lost         // out of moves: the player can take the second chance or try again
    }

    /// <summary>
    /// The "referee" of the game: tracks the current level, moves left, score and
    /// objectives, and decides when the player has won or lost.
    ///
    /// It doesn't know anything about how the board works. The BoardManager reports
    /// events to it (UseMove, CollectGem, AddScore, OnBoardSettled), and the UI listens
    /// to the Changed event to redraw itself.
    ///
    /// The flow of one level is a small state machine:
    ///
    ///   Menu ──Play──▶ LevelIntro ──"Play!"──▶ Playing ──goals done──▶ Won ──Next──▶ LevelIntro ...
    ///                                             │  ▲
    ///                                   out of moves  │ +5 moves (once per level)
    ///                                             ▼  │
    ///                                             Lost ──Try Again──▶ LevelIntro
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [SerializeField] BoardManager board;
        [SerializeField] int bonusPointsPerMoveLeft = 100;

        [Header("Second chance")]
        [Tooltip("Moves added when the player takes the second chance after running out.")]
        [SerializeField] int extraMovesOnContinue = 5;
        [Tooltip("How many second chances each attempt at a level gets.")]
        [SerializeField] int continuesPerLevel = 1;

        [Header("Tension")]
        [Tooltip("When this many moves are left, the game warns the player (banner + sound).")]
        [SerializeField] int lowMovesWarning = 3;

        [Header("Testing")]
        [Tooltip("Above 0: PLAY starts this level instead of the saved one. Leave at 0 for normal play.")]
        [SerializeField] int debugStartLevel;

        readonly Dictionary<GemType, int> collected = new Dictionary<GemType, int>();
        int continuesUsed;

        /// <summary>Raised whenever anything the UI shows has changed.</summary>
        public event Action Changed;

        /// <summary>Raised whenever State changes (Menu, LevelIntro, Playing, Won, Lost).</summary>
        public event Action<GameState> StateChanged;

        /// <summary>
        /// A gem that still counted towards a goal was just collected, at this world position.
        /// The UI flies a copy of it into the goal counter. (Gems collected after a goal is
        /// already complete don't fire this, so they don't fly anywhere.)
        /// </summary>
        public event Action<GemType, Vector3> GoalGemCollected;

        /// <summary>Moves just dropped to the warning level ("Only 3 moves left!").</summary>
        public event Action<int> LowMovesReached;

        public GameState State { get; private set; }
        public LevelConfig CurrentLevel { get; private set; }
        public int CurrentLevelNumber => CurrentLevel.levelNumber;
        public int MovesLeft { get; private set; }
        public int Score { get; private set; }
        public int MoveBonus { get; private set; }
        public bool IsPlaying => State == GameState.Playing;

        /// <summary>Stars for the last win, 1 to 3 (shown by the Level Complete celebration).</summary>
        public int StarsEarned { get; private set; }

        /// <summary>True while the "out of moves" popup may offer extra moves.</summary>
        public bool CanContinue => State == GameState.Lost && continuesUsed < continuesPerLevel;
        public int ExtraMovesOnContinue => extraMovesOnContinue;
        public int LowMovesWarning => lowMovesWarning;

        /// <summary>The level PLAY will start: the saved one (or the testing override).</summary>
        int SavedLevel => debugStartLevel > 0 ? debugStartLevel : PlayerProgress.Level;

        void Awake()
        {
            if (board == null)
                board = FindAnyObjectByType<BoardManager>();

            // Prepare the level PLAY will start, so the title screen can show its number.
            CurrentLevel = LevelGenerator.Generate(SavedLevel);
        }

        void Start()
        {
            // The game opens on the title screen; the PLAY button calls Play().
            ShowMenu();
        }

        /// <summary>Start the player's current level. Called by the title screen's PLAY button.</summary>
        public void Play() => StartLevel(SavedLevel);

        /// <summary>Go back to the title screen and clear the board.</summary>
        public void ShowMenu()
        {
            RecordLossIfLost();
            CurrentLevel = LevelGenerator.Generate(SavedLevel);
            SetState(GameState.Menu);
            board.ClearBoard();
            Changed?.Invoke();
        }

        /// <summary>Builds level "levelNumber" and shows its intro popup. The board fills in behind it.</summary>
        public void StartLevel(int levelNumber)
        {
            RecordLossIfLost();

            CurrentLevel = LevelGenerator.Generate(levelNumber);
            MovesLeft = CurrentLevel.moves;
            Score = 0;
            MoveBonus = 0;
            StarsEarned = 0;
            continuesUsed = 0;
            collected.Clear();

            board.BuildBoard(CurrentLevel.gemColors);
            Changed?.Invoke();
            SetState(GameState.LevelIntro);
        }

        /// <summary>Called by the intro popup's "Play!" button: hand the board to the player.</summary>
        public void BeginPlay()
        {
            if (State == GameState.LevelIntro)
                SetState(GameState.Playing);
        }

        public void RestartLevel() => StartLevel(CurrentLevelNumber);

        public void NextLevel() => StartLevel(CurrentLevelNumber + 1);

        /// <summary>
        /// The second chance: when the player runs out of moves, they may keep playing with
        /// a few extra moves. In commercial games this usually costs coins; here it's free,
        /// once per attempt. It turns "I lost" into "I can still do this!".
        /// </summary>
        public void ContinueWithExtraMoves()
        {
            if (!CanContinue)
                return;

            continuesUsed++;
            MovesLeft += extraMovesOnContinue;
            Changed?.Invoke();
            SetState(GameState.Playing);
        }

        void SetState(GameState state)
        {
            State = state;
            StateChanged?.Invoke(state);
        }

        /// <summary>Leaving a lost level (Try Again, Home) is what ends the win streak.</summary>
        void RecordLossIfLost()
        {
            if (State == GameState.Lost)
                PlayerProgress.RecordLoss();
        }

        // ---------------------------------------------------------------- called by the board

        public void UseMove()
        {
            MovesLeft = Mathf.Max(0, MovesLeft - 1);
            Changed?.Invoke();

            // Tension: tell the player when the end is near, once, at exactly the warning level.
            if (MovesLeft == lowMovesWarning)
                LowMovesReached?.Invoke(MovesLeft);
        }

        public void AddScore(int points)
        {
            Score += points;
            Changed?.Invoke();
        }

        public void CollectGem(GemType type, Vector3 worldPosition)
        {
            bool countsTowardGoal = IsStillNeeded(type);
            collected[type] = GetCollected(type) + 1;

            // Announce it BEFORE Changed, so the UI can mark the gem as "in flight" before it
            // redraws the goal counter. (The counter only ticks down when the gem arrives.)
            if (countsTowardGoal)
                GoalGemCollected?.Invoke(type, worldPosition);
            Changed?.Invoke();
        }

        bool IsStillNeeded(GemType type)
        {
            foreach (GemObjective objective in CurrentLevel.objectives)
                if (objective.gemType == type && GetRemaining(objective) > 0)
                    return true;
            return false;
        }

        /// <summary>Called when all falling and matching has finished after a move.</summary>
        public void OnBoardSettled()
        {
            if (!IsPlaying)
                return;

            if (AreObjectivesComplete())
            {
                // Reward unused moves, like most match-3 games do.
                MoveBonus = MovesLeft * bonusPointsPerMoveLeft;
                Score += MoveBonus;
                StarsEarned = StarsFor(MovesLeft, CurrentLevel.moves, continuesUsed);
                PlayerProgress.RecordWin(CurrentLevelNumber);
                Changed?.Invoke();
                SetState(GameState.Won);
            }
            else if (MovesLeft <= 0)
            {
                Changed?.Invoke();
                SetState(GameState.Lost);
            }
        }

        /// <summary>
        /// A simple first star rule (Milestone 4 replaces it with score targets measured by the
        /// level bot): finishing with a quarter of your moves left is 3 stars, a tenth is 2,
        /// otherwise 1. Needing the +5 moves second chance always gives 1 star.
        /// </summary>
        static int StarsFor(int movesLeft, int levelMoves, int continuesUsed)
        {
            if (continuesUsed > 0 || levelMoves <= 0)
                return 1;
            float share = movesLeft / (float)levelMoves;
            return share >= 0.25f ? 3 : share >= 0.1f ? 2 : 1;
        }

        // ---------------------------------------------------------------- objectives

        public int GetCollected(GemType type)
        {
            return collected.TryGetValue(type, out int count) ? count : 0;
        }

        public int GetRemaining(GemObjective objective)
        {
            return Mathf.Max(0, objective.amount - GetCollected(objective.gemType));
        }

        /// <summary>All the gems still needed, across every goal (for "only 4 left!" messages).</summary>
        public int TotalRemaining
        {
            get
            {
                int total = 0;
                foreach (GemObjective objective in CurrentLevel.objectives)
                    total += GetRemaining(objective);
                return total;
            }
        }

        public bool AreObjectivesComplete()
        {
            foreach (GemObjective objective in CurrentLevel.objectives)
                if (GetRemaining(objective) > 0)
                    return false;
            return true;
        }
    }
}
