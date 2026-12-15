using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// A little "news report" the BoardManager sends out every time it clears matched gems.
    ///
    /// The board doesn't play sounds, shake the camera or show "Great!" itself. It just
    /// announces what happened (an event), and other systems decide how to react.
    /// This is the OBSERVER pattern: add or remove effects without touching the board.
    /// </summary>
    public readonly struct MatchClearInfo
    {
        /// <summary>1 = the player's own match, 2 = the first chain reaction, 3 = the next...</summary>
        public readonly int Cascade;
        /// <summary>How many gems were cleared in this step.</summary>
        public readonly int GemCount;
        /// <summary>Length of the longest line in this step (3, 4, 5...).</summary>
        public readonly int LongestLine;
        /// <summary>Points scored for this step.</summary>
        public readonly int Points;
        /// <summary>World position in the middle of the cleared gems.</summary>
        public readonly Vector3 Center;

        public MatchClearInfo(int cascade, int gemCount, int longestLine, int points, Vector3 center)
        {
            Cascade = cascade;
            GemCount = gemCount;
            LongestLine = longestLine;
            Points = points;
            Center = center;
        }

        /// <summary>
        /// How exciting this moment is: 0 = an ordinary match, 1 = "Good!", 2 = "Great!",
        /// 3 = "Amazing!", 4+ = "Spectacular!". Chain reactions and long lines both count.
        /// Ordinary matches stay at 0 on purpose: if EVERY match gets fireworks,
        /// none of them feel special.
        /// </summary>
        public int ComboLevel
        {
            get
            {
                int lineBonus = LongestLine >= 5 ? 2 : LongestLine == 4 ? 1 : 0;
                return (Cascade - 1) + lineBonus;
            }
        }
    }
}
