using System;
using UnityEngine;
using UnityEngine.UI;

namespace GemKingdom
{
    /// <summary>
    /// The Level Complete celebration: a spinning gold sunburst, a purple ribbon that springs
    /// open with "LEVEL 5 COMPLETE!", and one to three gold stars that slam into their sockets.
    ///
    /// It was designed in Rive (Rive/win_stars.rml) and is played here by our own code, so
    /// the game needs no Rive runtime. The translation, piece by piece:
    ///   Rive shapes          -> sprites painted by CelebrationArt (same sizes and colours)
    ///   Rive timelines       -> KeyframeTrack objects (same frames, values and easing)
    ///   Rive state machine   -> "showing" on/off + one check per star: stars >= N?
    ///   Rive event           -> the StarLanded C# event, fired on the same frames
    ///   Rive artboard (720 x 640) -> one RectTransform of that size, scaled up 1.25x, so all
    ///                           positions below are Rive's numbers, copied as they are.
    ///
    /// It runs on UNSCALED time, so a hit-stop freeze can never pause it.
    /// </summary>
    public class WinCelebration : MonoBehaviour
    {
        /// <summary>A star just landed in its socket (1 = the first star, 2, 3).</summary>
        public static event Action<int> StarLanded;

        const float ArtboardWidth = 720f;
        const float ArtboardHeight = 640f;
        const float SpinSeconds = 4f;               // the sunburst turns 1/16 of a circle every 4 s...
        const float SpinAngle = 2f * Mathf.PI / 16f; // ...which, with 16 rays, looks like a seamless loop

        // Per star (left, middle, right), all copied from the Rive file.
        static readonly Vector2[] StarPositions = { new Vector2(196f, 342f), new Vector2(360f, 285f), new Vector2(524f, 342f) };
        static readonly float[] StarSizes = { 150f, 196f, 150f };     // star body width
        static readonly float[] RestAngles = { -0.3f, 0f, 0.3f };     // radians, tilted outwards
        static readonly float[] SpinInAngles = { -1.5f, -1.2f, 1.5f }; // spun back before the slam
        static readonly float[] BurstScales = { 1.25f, 1.55f, 1.25f };
        static readonly float[] BurstTurns = { 0.5f, -0.5f, 0.5f };
        const float StarStagger = 18f; // each star lands 18 frames (0.3 s) after the one before
        const float FirstLanding = 30f; // star 1 lands on frame 30 (0.5 s)

        // The pieces (back to front, the order Unity draws them).
        RectTransform rays, ribbon;
        Image raysImage, glowImage;
        CanvasGroup sockets;
        Text title;
        readonly RectTransform[] stars = new RectTransform[3];
        readonly Image[] starImages = new Image[3];
        readonly RectTransform[] bursts = new RectTransform[3];
        readonly CanvasGroup[] burstGroups = new CanvasGroup[3];

        // The "timelines".
        KeyframeTrack ribbonScaleX, ribbonScaleY, socketsAlpha, glowAlpha, raysAlpha, raysScale;
        readonly KeyframeTrack[] starAlpha = new KeyframeTrack[3], starScaleX = new KeyframeTrack[3],
            starScaleY = new KeyframeTrack[3], starAngle = new KeyframeTrack[3],
            burstAlpha = new KeyframeTrack[3], burstScale = new KeyframeTrack[3], burstAngle = new KeyframeTrack[3];

        // The "state machine": showing or hidden, and how many stars this time.
        bool showing;
        int starsToShow;
        float time;        // seconds since Play
        float lastFrame;   // the frame we drew last time, to spot the moment a star lands
        float spinTime;

        // ------------------------------------------------------------------ building

        /// <summary>
        /// Builds the celebration inside "parent" (the popup box). Its top edge sits "offset"
        /// above the box's top, so the ribbon covers the box's title and the stars rise above it.
        /// </summary>
        public static WinCelebration Create(RectTransform parent, float scale, Vector2 offset)
        {
            var root = UiKit.Box("WinCelebration", parent, new Vector2(0.5f, 1f), new Vector2(ArtboardWidth, ArtboardHeight), offset);
            root.pivot = new Vector2(0.5f, 1f);
            root.localScale = Vector3.one * scale;
            var celebration = root.gameObject.AddComponent<WinCelebration>();
            celebration.Build(root);
            celebration.BuildTimelines();
            celebration.ApplyHidden();
            return celebration;
        }

        void Build(RectTransform root)
        {
            // Rive's draw order is front to back; Unity's is back to front, so this list is reversed.
            rays = Place("Sunburst", root, CelebrationArt.Sunburst, new Vector2(360f, 310f), new Vector2(640f, 640f));
            raysImage = rays.GetComponent<Image>();
            glowImage = Place("Glow", root, CelebrationArt.Glow, new Vector2(360f, 320f), new Vector2(560f, 560f * 0.75f)).GetComponent<Image>();

            var socketGroup = UiKit.Rect("Sockets", root, Vector2.zero, Vector2.one);
            sockets = socketGroup.gameObject.AddComponent<CanvasGroup>();
            for (int i = 0; i < 3; i++)
            {
                float size = CelebrationArt.SocketArtSize * StarSizes[i] / 196f;
                Place($"Socket {i + 1}", socketGroup, CelebrationArt.Socket, StarPositions[i], new Vector2(size, size))
                    .localRotation = RiveAngle(RestAngles[i]);
            }

            ribbon = Place("Ribbon", root, CelebrationArt.Ribbon, new Vector2(360f, 532f), CelebrationArt.RibbonArtSize);
            var titleRect = UiKit.Box("Title", ribbon, new Vector2(0.5f, 0.5f), new Vector2(500f, 90f), new Vector2(0f, 4f));
            title = UiKit.Label(titleRect, "LEVEL COMPLETE!", 50, Color.white);
            var outline = titleRect.GetComponent<Outline>();
            outline.effectColor = new Color32(0x2E, 0x0B, 0x5C, 0xFF);
            outline.effectDistance = new Vector2(4f, -4f);

            for (int i = 0; i < 3; i++)
            {
                float size = CelebrationArt.StarArtSize * StarSizes[i] / 196f;
                stars[i] = Place($"Star {i + 1}", root, CelebrationArt.Star, StarPositions[i], new Vector2(size, size));
                starImages[i] = stars[i].GetComponent<Image>();
            }

            // Sparkle bursts: six twinkles around each star that fly outward when it lands.
            Vector2[] sparkOffsets = { new Vector2(115f, 0f), new Vector2(57f, 100f), new Vector2(-57f, 100f),
                                       new Vector2(-115f, 0f), new Vector2(-57f, -100f), new Vector2(57f, -100f) };
            for (int i = 0; i < 3; i++)
            {
                // A group only (no picture of its own): turning or fading it moves all six sparkles.
                bursts[i] = UiKit.Box($"Burst {i + 1}", root, new Vector2(0f, 1f), Vector2.zero,
                    new Vector2(StarPositions[i].x, -StarPositions[i].y));
                burstGroups[i] = bursts[i].gameObject.AddComponent<CanvasGroup>();
                for (int s = 0; s < sparkOffsets.Length; s++)
                {
                    bool big = s % 2 == 0;
                    var spark = UiKit.Box("Spark", bursts[i], new Vector2(0.5f, 0.5f), Vector2.one * (big ? 40f : 26f),
                        new Vector2(sparkOffsets[s].x, -sparkOffsets[s].y));
                    UiKit.AddImage(spark, CelebrationArt.Sparkle,
                        tint: big ? new Color32(0xFF, 0xF7, 0xCF, 0xFF) : new Color32(0xFF, 0xE2, 0x7A, 0xFF));
                }
            }
        }

        /// <summary>
        /// Adds an image centred on a point given in RIVE coordinates (from the artboard's
        /// top-left corner, y pointing down). Unity's y points up, hence the minus sign.
        /// </summary>
        static RectTransform Place(string name, RectTransform parent, Sprite sprite, Vector2 rivePosition, Vector2 size)
        {
            var rect = UiKit.Box(name, parent, new Vector2(0f, 1f), size, new Vector2(rivePosition.x, -rivePosition.y));
            UiKit.AddImage(rect, sprite);
            return rect;
        }

        /// <summary>Rive angles are radians turning clockwise; Unity's are degrees turning anticlockwise.</summary>
        static Quaternion RiveAngle(float radians) => Quaternion.Euler(0f, 0f, -radians * Mathf.Rad2Deg);

        /// <summary>The keyframes, copied from the Rive timelines "Reveal" and "Star N Pop" (60 frames = 1 s).</summary>
        void BuildTimelines()
        {
            // Reveal: the ribbon springs open (wide with an elastic wobble, tall with an overshoot),
            // the sockets fade in, the glow and the sunburst bloom.
            ribbonScaleX = new KeyframeTrack().Elastic(0, 0.2f, 0.7f, 0.45f).Key(36, 1f);
            ribbonScaleY = new KeyframeTrack().Cubic(0, 0f, 0.34f, 1.56f, 0.64f, 1f).Key(16, 1f);
            socketsAlpha = new KeyframeTrack().EaseOut(0, 0f).Key(14, 1f);
            glowAlpha = new KeyframeTrack().EaseOut(0, 0f).Key(24, 1f);
            raysAlpha = new KeyframeTrack().EaseOut(0, 0f).Key(30, 1f);
            raysScale = new KeyframeTrack().EaseOut(0, 0.5f).Key(40, 1f);

            // Each star: hidden, then appears 2.2x big and spun back, SLAMS down (ease-in, like
            // falling), squashes flat on impact (1.15 wide, 0.8 tall), then wobbles back to 1.
            for (int i = 0; i < 3; i++)
            {
                float land = FirstLanding + i * StarStagger; // 30, 48, 66
                float appear = land - 9f;                     // 21, 39, 57
                starAlpha[i] = new KeyframeTrack().Hold(0, 0f).Linear(appear, 0f).Key(appear + 5f, 1f);
                starScaleX[i] = new KeyframeTrack().Hold(0, 0f).Cubic(appear, 2.2f, 0.55f, 0f, 1f, 0.45f)
                    .Elastic(land, 1.15f, 0.6f, 0.4f).Key(land + 26f, 1f);
                starScaleY[i] = new KeyframeTrack().Hold(0, 0f).Cubic(appear, 2.2f, 0.55f, 0f, 1f, 0.45f)
                    .Elastic(land, 0.8f, 0.6f, 0.4f).Key(land + 26f, 1f);
                starAngle[i] = new KeyframeTrack().EaseOut(appear, SpinInAngles[i]).Key(land, RestAngles[i]);

                // The sparkles pop on the landing frame, grow, turn and fade out.
                burstAlpha[i] = new KeyframeTrack().Hold(0, 0f).Linear(land, 1f).Key(land + 28f, 0f);
                burstScale[i] = new KeyframeTrack().EaseOut(land, i == 1 ? 0.5f : 0.4f).Key(land + 28f, BurstScales[i]);
                burstAngle[i] = new KeyframeTrack().EaseOut(land, 0f).Key(land + 28f, BurstTurns[i]);
            }
        }

        // ------------------------------------------------------------------ playing

        /// <summary>Play from the start: award "stars" (0 to 3) with this ribbon text.</summary>
        public void Play(int stars, string ribbonText)
        {
            starsToShow = Mathf.Clamp(stars, 0, 3);
            title.text = ribbonText;
            showing = true;
            time = 0f;
            lastFrame = -1f;
            ApplyPose(0f);
        }

        /// <summary>Hide everything, ready to replay from the start next time.</summary>
        public void Stop()
        {
            showing = false;
            ApplyHidden();
        }

        void Update()
        {
            if (!showing)
                return;

            time += Time.unscaledDeltaTime;
            spinTime += Time.unscaledDeltaTime;
            float frame = time * KeyframeTrack.FramesPerSecond;
            ApplyPose(frame);

            // The "event": did a star's landing frame pass since the last time we drew?
            for (int i = 0; i < starsToShow; i++)
            {
                float land = FirstLanding + i * StarStagger;
                if (lastFrame < land && frame >= land)
                    StarLanded?.Invoke(i + 1);
            }
            lastFrame = frame;
        }

        void ApplyPose(float frame)
        {
            ribbon.localScale = new Vector3(ribbonScaleX.Evaluate(frame), ribbonScaleY.Evaluate(frame), 1f);
            sockets.alpha = socketsAlpha.Evaluate(frame);
            SetAlpha(glowImage, glowAlpha.Evaluate(frame));
            SetAlpha(raysImage, raysAlpha.Evaluate(frame));
            rays.localScale = Vector3.one * raysScale.Evaluate(frame);
            rays.localRotation = RiveAngle(spinTime / SpinSeconds % 1f * SpinAngle);

            for (int i = 0; i < 3; i++)
            {
                bool earned = i < starsToShow;
                stars[i].gameObject.SetActive(earned);
                bursts[i].gameObject.SetActive(earned);
                if (!earned)
                    continue; // an empty socket is the "you missed this star" message

                SetAlpha(starImages[i], starAlpha[i].Evaluate(frame));
                stars[i].localScale = new Vector3(starScaleX[i].Evaluate(frame), starScaleY[i].Evaluate(frame), 1f);
                stars[i].localRotation = RiveAngle(starAngle[i].Evaluate(frame));

                burstGroups[i].alpha = burstAlpha[i].Evaluate(frame);
                bursts[i].localScale = Vector3.one * burstScale[i].Evaluate(frame);
                bursts[i].localRotation = RiveAngle(burstAngle[i].Evaluate(frame));
            }
        }

        /// <summary>The "Hidden" pose: ribbon folded to nothing, everything else invisible.</summary>
        void ApplyHidden()
        {
            ribbon.localScale = new Vector3(0f, 0f, 1f);
            sockets.alpha = 0f;
            SetAlpha(glowImage, 0f);
            SetAlpha(raysImage, 0f);
            for (int i = 0; i < 3; i++)
            {
                stars[i].gameObject.SetActive(false);
                bursts[i].gameObject.SetActive(false);
            }
        }

        static void SetAlpha(Image image, float alpha)
        {
            Color c = image.color;
            c.a = Mathf.Clamp01(alpha);
            image.color = c;
        }
    }
}
