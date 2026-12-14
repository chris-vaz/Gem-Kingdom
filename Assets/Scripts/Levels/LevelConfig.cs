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
    /// The settings for one level. Because it's [Serializable], you can edit levels in the
    /// Inspector: select the "GameManager" object in the scene and expand "Levels".
    ///
    /// LATER: turn this into a ScriptableObject so each level becomes its own asset file.
    /// </summary>
    [Serializable]
    public class LevelConfig
    {
        public string levelName = "Level";
        public int moves = 25;
        public List<GemObjective> objectives = new List<GemObjective>();

        public static List<LevelConfig> CreateDefaultLevels()
        {
            return new List<LevelConfig>
            {
                new LevelConfig
                {
                    levelName = "Level 1",
                    moves = 25,
                    objectives = { new GemObjective(GemType.Ruby, 20), new GemObjective(GemType.Sapphire, 15) }
                },
                new LevelConfig
                {
                    levelName = "Level 2",
                    moves = 22,
                    objectives = { new GemObjective(GemType.Emerald, 25), new GemObjective(GemType.Topaz, 25) }
                },
                new LevelConfig
                {
                    levelName = "Level 3",
                    moves = 25,
                    objectives =
                    {
                        new GemObjective(GemType.Amethyst, 25),
                        new GemObjective(GemType.Ruby, 25),
                        new GemObjective(GemType.Sapphire, 25)
                    }
                },
            };
        }
    }
}
