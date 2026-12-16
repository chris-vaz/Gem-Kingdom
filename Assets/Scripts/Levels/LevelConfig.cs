using System;
using System.Collections.Generic;

namespace GemKingdom
{
    /// <summary>"Collect X gems of type Y".</summary>
    [Serializable]
    public class GemObjective
    {
        public GemType gemType = GemType.Ruby;
        public int amount = 20;

        public GemObjective() { }

        public GemObjective(GemType gemType, int amount)
        {
            this.gemType = gemType;
            this.amount = amount;
        }
    }

    /// <summary>
    /// The settings for one level: how many moves, which gems to collect, how many gem
    /// colours are on the board, and how hard it is meant to be.
    ///
    /// Levels are no longer typed in by hand: LevelGenerator.Generate(levelNumber) builds
    /// this from the level number, so there are as many levels as you like.
    /// </summary>
    [Serializable]
    public class LevelConfig
    {
        public int levelNumber = 1;
        public string levelName = "Level 1";
        public LevelDifficulty difficulty = LevelDifficulty.Easy;
        public int moves = 25;

        /// <summary>How many gem types appear on the board (4 or 5). Fewer colours = more matches.</summary>
        public int gemColors = GemTypes.Count;

        public List<GemObjective> objectives = new List<GemObjective>();

        /// <summary>The total number of gems the level asks for, across all goals.</summary>
        public int TotalGoalGems
        {
            get
            {
                int total = 0;
                foreach (GemObjective objective in objectives)
                    total += objective.amount;
                return total;
            }
        }
    }
}
