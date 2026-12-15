using System;
using System.Collections.Generic;
using UnityEngine;

namespace GemKingdom
{
    public enum GameState
    {
        Menu,      // on the title screen (listed first, so it's the default value)
        Playing,
        Won,
        Lost
    }

    /// <summary>
    /// The "referee" of the game: tracks the current level, moves left, score and
    /// objectives, and decides when the player has won or lost.
    ///
    /// It doesn't know anything about how the board works. The BoardManager reports
    /// events to it (UseMove, CollectGem, AddScore, OnBoardSettled), and the UI listens
    /// to the Changed event to redraw itself.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [SerializeField] BoardManager board;
        [SerializeField] int bonusPointsPerMoveLeft = 100;
        [SerializeField] List<LevelConfig> levels = LevelConfig.CreateDefaultLevels();

        readonly Dictionary<GemType, int> collected = new Dictionary<GemType, int>();

        /// <summary>Raised whenever anything the UI shows has changed.</summary>
        public event Action Changed;

        /// <summary>Raised when the title screen opens (Menu), a level starts (Playing), is won (Won) or is lost (Lost).</summary>
        public event Action<GameState> StateChanged;

        public GameState State { get; private set; }
        public int CurrentLevelIndex { get; private set; }
        public LevelConfig CurrentLevel => levels[CurrentLevelIndex];
        public int MovesLeft { get; private set; }
        public int Score { get; private set; }
        public int MoveBonus { get; private set; }
        public bool IsPlaying => State == GameState.Playing;
        public bool HasNextLevel => CurrentLevelIndex < levels.Count - 1;

        void Awake()
        {
            if (board == null)
                board = FindAnyObjectByType<BoardManager>();
            if (levels == null || levels.Count == 0)
                levels = LevelConfig.CreateDefaultLevels();
        }

        void Start()
        {
            // The game opens on the title screen; the PLAY button calls Play().
            ShowMenu();
        }

        /// <summary>Start (or continue) the current level. Called by the title screen's PLAY button.</summary>
        public void Play() => StartLevel(CurrentLevelIndex);

        /// <summary>Go back to the title screen and clear the board.</summary>
        public void ShowMenu()
        {
            State = GameState.Menu;
            board.ClearBoard();
            Changed?.Invoke();
            StateChanged?.Invoke(State);
        }

        public void StartLevel(int index)
        {
            CurrentLevelIndex = Mathf.Clamp(index, 0, levels.Count - 1);
            MovesLeft = CurrentLevel.moves;
            Score = 0;
            MoveBonus = 0;
            collected.Clear();
            State = GameState.Playing;

            board.BuildBoard();
            Changed?.Invoke();
            StateChanged?.Invoke(State);
        }

        public void RestartLevel() => StartLevel(CurrentLevelIndex);

        public void NextLevel() => StartLevel(HasNextLevel ? CurrentLevelIndex + 1 : 0);

        // ---------------------------------------------------------------- called by the board

        public void UseMove()
        {
            MovesLeft = Mathf.Max(0, MovesLeft - 1);
            Changed?.Invoke();
        }

        public void AddScore(int points)
        {
            Score += points;
            Changed?.Invoke();
        }

        public void CollectGem(GemType type)
        {
            collected[type] = GetCollected(type) + 1;
            Changed?.Invoke();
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
                State = GameState.Won;
                Changed?.Invoke();
                StateChanged?.Invoke(State);
            }
            else if (MovesLeft <= 0)
            {
                State = GameState.Lost;
                Changed?.Invoke();
                StateChanged?.Invoke(State);
            }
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

        public bool AreObjectivesComplete()
        {
            foreach (GemObjective objective in CurrentLevel.objectives)
                if (GetRemaining(objective) > 0)
                    return false;
            return true;
        }
    }
}
