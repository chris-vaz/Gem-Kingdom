using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// How hard a level is meant to be. Players see it on the level intro popup and the HUD,
    /// just like the "Hard Level" warnings in commercial match-3 games. A warning makes a hard
    /// level feel like a challenge you chose to take on, not an unfair wall.
    /// </summary>
    public enum LevelDifficulty
    {
        Easy,
        Medium,
        Hard,
        SuperHard
    }

    public static class LevelDifficultyInfo
    {
        /// <summary>The text on the badge. Easy and Medium levels show no badge.</summary>
        public static string Label(LevelDifficulty difficulty)
        {
            switch (difficulty)
            {
                case LevelDifficulty.Hard:      return "HARD LEVEL";
                case LevelDifficulty.SuperHard: return "SUPER HARD";
                default:                        return "";
            }
        }

        public static bool ShowsBadge(LevelDifficulty difficulty) => difficulty >= LevelDifficulty.Hard;

        /// <summary>Badge colour: red for hard, deep purple for super hard.</summary>
        public static Color BadgeColor(LevelDifficulty difficulty)
        {
            return difficulty == LevelDifficulty.SuperHard
                ? new Color32(0xB4, 0x4C, 0xFF, 0xFF)
                : new Color32(0xFF, 0x4D, 0x5E, 0xFF);
        }
    }
}
