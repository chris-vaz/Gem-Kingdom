using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// Makes sure the "game feel" systems (sound, hit-stop and screen shake) exist when the game starts,
    /// even in a scene that was saved before they were added.
    ///
    /// [RuntimeInitializeOnLoadMethod] tells Unity to call this method automatically after
    /// a scene loads, without it being attached to any GameObject.
    ///
    /// Tip: menu "Gem Kingdom > Rebuild Game Scene" adds these objects to the scene for real,
    /// so you can see and tweak them in the Inspector even when the game isn't running.
    /// </summary>
    public static class GameFeelBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AddMissingSystems()
        {
            // Only in scenes that actually have a Gem Kingdom board.
            if (Object.FindAnyObjectByType<BoardManager>() == null)
                return;

            if (Object.FindAnyObjectByType<SoundManager>() == null)
                new GameObject("SoundManager").AddComponent<SoundManager>();

            Camera camera = Camera.main;
            if (Object.FindAnyObjectByType<HitStop>() == null)
                new GameObject("HitStop").AddComponent<HitStop>();

            if (camera != null && camera.GetComponent<CameraShake>() == null)
                camera.gameObject.AddComponent<CameraShake>();
        }
    }
}
