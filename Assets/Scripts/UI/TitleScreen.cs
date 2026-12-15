using UnityEngine;
using UnityEngine.UI;

namespace GemKingdom
{
    /// <summary>
    /// The title screen (the "landing page" of the game): logo, PLAY button and sound toggle.
    ///
    /// It's built in LAYERS, back to front, like sheets of paper on a desk:
    ///   1. a purple gradient background
    ///   2. gems drifting slowly upwards (depth and movement)
    ///   3. a rotating sunburst and a soft glow (draws the eye to the centre)
    ///   4. the logo, gently bobbing and "breathing"
    ///   5. the tagline and a pulsing PLAY button
    ///   6. twinkling sparkles on top
    ///
    /// Every animation here is a simple formula of time, usually a sine wave:
    /// Mathf.Sin(time) smoothly swings between -1 and 1 forever, perfect for idle motion.
    /// </summary>
    public class TitleScreen : MonoBehaviour
    {
        const int FloatingGemCount = 16;
        const float FadeDuration = 0.35f;

        GameManager gameManager;
        CanvasGroup group;
        RectTransform root;

        RectTransform rays;
        Image glow;
        RectTransform logo;
        RectTransform playWrapper;
        Text levelLabel;
        Image soundIcon;

        RectTransform[] gems;
        float[] gemSpeeds;
        float[] gemSpins;
        RectTransform[] sparkles;
        float[] sparkleOffsets;

        float time;
        float fadeTarget = 1f;
        float logoIntro;

        // ---------------------------------------------------------------- building

        public static TitleScreen Create(Transform canvas, GameManager gameManager)
        {
            RectTransform root = UiKit.Rect("TitleScreen", canvas, Vector2.zero, Vector2.one);

            // Unity gotcha: AddComponent runs OnEnable() IMMEDIATELY, before we get the chance
            // to fill in gameManager below, so OnEnable would subscribe to nothing.
            // The fix: switch the object off first, set everything up, then switch it on.
            // OnEnable then runs at the end, with all the references in place.
            root.gameObject.SetActive(false);
            var title = root.gameObject.AddComponent<TitleScreen>();
            title.root = root;
            title.gameManager = gameManager;
            title.group = root.gameObject.AddComponent<CanvasGroup>();
            title.Build();
            root.gameObject.SetActive(true);
            return title;
        }

        void Build()
        {
            // 1. Background: an opaque gradient. raycastTarget = true makes it block taps,
            //    so nothing behind the title screen can be pressed by accident.
            Image background = UiKit.AddImage(UiKit.Rect("Background", root, Vector2.zero, Vector2.one),
                GemSpriteFactory.CreateVerticalGradient(new Color(0.09f, 0.05f, 0.2f), new Color(0.38f, 0.19f, 0.58f)));
            background.raycastTarget = true;

            // 2. Floating gems, spread across the screen at random.
            RectTransform gemLayer = UiKit.Rect("FloatingGems", root, Vector2.zero, Vector2.one);
            gems = new RectTransform[FloatingGemCount];
            gemSpeeds = new float[FloatingGemCount];
            gemSpins = new float[FloatingGemCount];
            for (int i = 0; i < FloatingGemCount; i++)
            {
                float size = Random.Range(70f, 170f);
                var anchor = new Vector2(Random.value, Random.value);
                RectTransform gem = UiKit.Box($"Gem {i}", gemLayer, anchor, new Vector2(size, size));
                var type = (GemType)(i % GemTypes.Count);

                // Smaller gems are fainter and slower, so they look further away (a "parallax" trick).
                float depth = Mathf.InverseLerp(70f, 170f, size);
                UiKit.AddImage(gem, GemSpriteFactory.GetGemSprite(type), tint: new Color(1f, 1f, 1f, Mathf.Lerp(0.18f, 0.45f, depth)));
                gem.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

                gems[i] = gem;
                gemSpeeds[i] = Mathf.Lerp(0.015f, 0.045f, depth); // screen heights per second
                gemSpins[i] = Random.Range(-25f, 25f);             // degrees per second
            }

            // 3. Sunburst rays and a warm glow behind the logo.
            rays = UiKit.Box("Rays", root, new Vector2(0.5f, 0.66f), new Vector2(1700f, 1700f));
            UiKit.AddImage(rays, UiKit.Sprite("rays"), tint: new Color(1f, 0.9f, 0.6f, 0.16f));
            glow = UiKit.AddImage(UiKit.Box("Glow", root, new Vector2(0.5f, 0.66f), new Vector2(1300f, 1100f)),
                UiKit.Sprite("glow"), tint: new Color(1f, 0.78f, 0.35f, 0.32f));

            // 4. The logo (keeps its 5:3 shape thanks to preserveAspect).
            logo = UiKit.Box("Logo", root, new Vector2(0.5f, 0.66f), new Vector2(1000f, 600f));
            UiKit.AddImage(logo, UiKit.Sprite("logo")).preserveAspect = true;

            // 5. Tagline, PLAY button and the level it will start.
            UiKit.Label(UiKit.Box("Tagline", root, new Vector2(0.5f, 0.455f), new Vector2(1000f, 90f)),
                "Match Gems. Build Your Kingdom.", 56, UiKit.Cream);

            // The button sits inside a "wrapper" that pulses. The button itself uses its own
            // scale for the press animation, and two animations fighting over one scale would glitch.
            playWrapper = UiKit.Box("PlayWrapper", root, new Vector2(0.5f, 0.32f), new Vector2(540f, 190f));
            UiKit.TextButton("PlayButton", playWrapper, new Vector2(0.5f, 0.5f), new Vector2(540f, 190f), "PLAY", "button_green",
                () => gameManager.Play());
            levelLabel = UiKit.Label(UiKit.Box("Level", root, new Vector2(0.5f, 0.32f), new Vector2(600f, 70f), new Vector2(0f, -140f)),
                "Level 1", 48, UiKit.Gold);

            // Sound on/off, near the bottom.
            UiKit.IconButton("SoundButton", root, new Vector2(0.5f, 0f), 130f, IconForSound(), ToggleSound, out soundIcon,
                new Vector2(0f, 150f));

            // Version number in the corner (handy when testing builds).
            var version = UiKit.Box("Version", root, new Vector2(1f, 0f), new Vector2(240f, 60f), new Vector2(-140f, 50f));
            UiKit.Label(version, "v" + GameInfo.Version, 34, new Color(1f, 1f, 1f, 0.55f));

            // 6. Sparkles twinkling around the logo.
            Vector2[] spots = { new(-430, 170), new(420, 230), new(470, -120), new(-460, -150), new(-150, 300), new(220, -250) };
            sparkles = new RectTransform[spots.Length];
            sparkleOffsets = new float[spots.Length];
            for (int i = 0; i < spots.Length; i++)
            {
                RectTransform sparkle = UiKit.Box($"Sparkle {i}", root, new Vector2(0.5f, 0.66f), new Vector2(110f, 110f), spots[i]);
                UiKit.AddImage(sparkle, UiKit.Sprite("sparkle"), tint: new Color(1f, 0.95f, 0.75f));
                sparkles[i] = sparkle;
                sparkleOffsets[i] = i * 1.7f; // so they don't all twinkle at the same moment
            }
        }

        // ---------------------------------------------------------------- showing and hiding

        void OnEnable()
        {
            if (gameManager != null)
                gameManager.StateChanged += OnStateChanged;
            GameSettings.Changed += RefreshSoundIcon;
        }

        void OnDisable()
        {
            if (gameManager != null)
                gameManager.StateChanged -= OnStateChanged;
            GameSettings.Changed -= RefreshSoundIcon;
        }

        void Start()
        {
            // The game starts on the title screen.
            Show(instant: true);
        }

        void OnStateChanged(GameState state)
        {
            if (state == GameState.Menu)
                Show(instant: false);
            else
                Hide();
        }

        void Show(bool instant)
        {
            levelLabel.text = gameManager.CurrentLevel.levelName;
            fadeTarget = 1f;
            if (instant)
                group.alpha = 1f;
            group.blocksRaycasts = true; // catch every tap while visible
            group.interactable = true;
            logoIntro = 0f;
        }

        void Hide()
        {
            fadeTarget = 0f;
            group.blocksRaycasts = false; // let taps through to the game straight away
            group.interactable = false;
        }

        void ToggleSound()
        {
            GameSettings.SoundOn = !GameSettings.SoundOn;
        }

        void RefreshSoundIcon()
        {
            soundIcon.sprite = UiKit.Sprite(IconForSound());
        }

        static string IconForSound() => GameSettings.SoundOn ? "icon_sound_on" : "icon_sound_off";

        // ---------------------------------------------------------------- animation

        void Update()
        {
            float dt = Time.unscaledDeltaTime;

            // Fade towards the target alpha. When fully hidden, skip all the animation work.
            group.alpha = Mathf.MoveTowards(group.alpha, fadeTarget, dt / FadeDuration);
            if (group.alpha <= 0f)
                return;

            time += dt;
            logoIntro += dt;

            // Rays turn slowly; the glow "breathes".
            rays.localRotation = Quaternion.Euler(0f, 0f, -time * 6f);
            Color g = glow.color;
            g.a = 0.26f + Mathf.Sin(time * 1.6f) * 0.08f;
            glow.color = g;

            // Logo: pops in when the title appears, then bobs up and down gently forever.
            float intro = Easing.EaseOutBack(Mathf.Clamp01(logoIntro / 0.6f));
            float breathe = 1f + Mathf.Sin(time * 2f) * 0.015f;
            logo.localScale = Vector3.one * Mathf.LerpUnclamped(0.5f, 1f, intro) * breathe;
            logo.anchoredPosition = new Vector2(0f, Mathf.Sin(time * 1.3f) * 12f);

            // PLAY button: a slow pulse that says "press me!".
            playWrapper.localScale = Vector3.one * (1f + Mathf.Sin(time * 3.2f) * 0.035f);

            // Floating gems drift up and spin; when one leaves the top it wraps to the bottom.
            for (int i = 0; i < gems.Length; i++)
            {
                RectTransform gem = gems[i];
                Vector2 anchor = gem.anchorMin;
                anchor.y += gemSpeeds[i] * dt;
                anchor.x += Mathf.Sin(time * 0.5f + i) * 0.004f * dt; // a slight side-to-side sway
                if (anchor.y > 1.1f)
                {
                    anchor.y = -0.1f;
                    anchor.x = Random.value;
                }
                gem.anchorMin = gem.anchorMax = anchor;
                gem.localRotation *= Quaternion.Euler(0f, 0f, gemSpins[i] * dt);
            }

            // Sparkles: each one grows and fades on its own rhythm (|sin| goes 0 → 1 → 0).
            for (int i = 0; i < sparkles.Length; i++)
            {
                float twinkle = Mathf.Pow(Mathf.Abs(Mathf.Sin(time * 1.4f + sparkleOffsets[i])), 3f);
                sparkles[i].localScale = Vector3.one * twinkle;
                sparkles[i].localRotation = Quaternion.Euler(0f, 0f, time * 40f + i * 30f);
            }
        }
    }
}
