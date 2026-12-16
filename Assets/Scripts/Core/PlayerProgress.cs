using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// What the player has achieved, remembered between sessions (saved with PlayerPrefs,
    /// like GameSettings): the level they're on and their current win streak.
    ///
    /// Notice how little needs saving. Levels are generated from their number, so "the
    /// player is on level 57" is all we need to rebuild their whole journey.
    /// </summary>
    public static class PlayerProgress
    {
        const string LevelKey = "GemKingdom.Level";
        const string StreakKey = "GemKingdom.WinStreak";
        const string BestStreakKey = "GemKingdom.BestWinStreak";

        /// <summary>The level the player plays next (starts at 1).</summary>
        public static int Level => Mathf.Max(1, PlayerPrefs.GetInt(LevelKey, 1));

        /// <summary>Levels won in a row without losing.</summary>
        public static int WinStreak => PlayerPrefs.GetInt(StreakKey, 0);

        public static int BestWinStreak => PlayerPrefs.GetInt(BestStreakKey, 0);

        /// <summary>Call when a level is won: unlock the next one and grow the streak.</summary>
        public static void RecordWin(int levelNumber)
        {
            if (levelNumber >= Level)
                PlayerPrefs.SetInt(LevelKey, levelNumber + 1);

            int streak = WinStreak + 1;
            PlayerPrefs.SetInt(StreakKey, streak);
            if (streak > BestWinStreak)
                PlayerPrefs.SetInt(BestStreakKey, streak);
            PlayerPrefs.Save();
        }

        /// <summary>Call when a level is lost for good: the streak starts again.</summary>
        public static void RecordLoss()
        {
            PlayerPrefs.SetInt(StreakKey, 0);
            PlayerPrefs.Save();
        }

        /// <summary>Back to level 1 (handy while testing).</summary>
        public static void ResetAll()
        {
            PlayerPrefs.DeleteKey(LevelKey);
            PlayerPrefs.DeleteKey(StreakKey);
            PlayerPrefs.DeleteKey(BestStreakKey);
            PlayerPrefs.Save();
        }
    }
}
