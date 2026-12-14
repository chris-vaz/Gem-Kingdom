using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// Every kind of gem that can appear on the board.
    /// "None" is used to mark an empty cell (for example while gems are falling).
    /// </summary>
    public enum GemType
    {
        None = -1,
        Ruby,      // red
        Sapphire,  // blue
        Emerald,   // green
        Topaz,     // yellow
        Amethyst   // purple
    }

    /// <summary>
    /// Helper data about gem types (colours, names, how many there are).
    /// </summary>
    public static class GemTypes
    {
        /// <summary>How many playable gem types exist (Ruby..Amethyst).</summary>
        public const int Count = 5;

        public static GemType Random()
        {
            return (GemType)UnityEngine.Random.Range(0, Count);
        }

        public static Color GetColor(GemType type)
        {
            switch (type)
            {
                case GemType.Ruby:     return new Color(0.92f, 0.20f, 0.26f);
                case GemType.Sapphire: return new Color(0.18f, 0.52f, 0.96f);
                case GemType.Emerald:  return new Color(0.20f, 0.78f, 0.36f);
                case GemType.Topaz:    return new Color(1.00f, 0.78f, 0.12f);
                case GemType.Amethyst: return new Color(0.66f, 0.34f, 0.92f);
                default:               return Color.white;
            }
        }
    }
}
