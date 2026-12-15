using System;
using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// Player settings that are remembered between sessions (sound on/off).
    ///
    /// PlayerPrefs is Unity's simple save system: it stores small values (numbers, text)
    /// under a name ("key"), on the player's device. Perfect for settings; for bigger
    /// save data (levels, stars) you'd usually save a file instead.
    ///
    /// It's a static class: there is only ever one set of settings, and any script can
    /// read it without needing a reference to an object.
    /// </summary>
    public static class GameSettings
    {
        const string SoundKey = "GemKingdom.SoundOn";

        /// <summary>Raised whenever a setting changes, so buttons can update their icons.</summary>
        public static event Action Changed;

        public static bool SoundOn
        {
            get => PlayerPrefs.GetInt(SoundKey, 1) == 1;
            set
            {
                PlayerPrefs.SetInt(SoundKey, value ? 1 : 0);
                PlayerPrefs.Save();
                Changed?.Invoke();
            }
        }
    }
}
