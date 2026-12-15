using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GemKingdom
{
    /// <summary>
    /// Builds and updates everything on screen while playing:
    ///   - top bar (HUD): moves left, the level's goals under a ribbon, and the score
    ///   - bottom bar: home, sound and restart buttons
    ///   - combo callouts ("Great!") when the board reports a big moment
    ///   - the popup when a level is won or lost
    ///   - the title screen (see TitleScreen.cs), drawn on top of everything
    ///
    /// The UI is built from code using UiKit, so the project works without any prefabs.
    /// Once you're comfortable with Unity's UI tools, a great exercise is to rebuild one
    /// part of this as a prefab in the editor and compare the two approaches.
    /// </summary>
    public class GameUI : MonoBehaviour
    {
        // The canvas is designed for a 1080x1920 (portrait phone) screen and scales from there.
        static readonly Vector2 ReferenceResolution = new Vector2(1080, 1920);
        const float HudWidth = 1040f;
        const float HudPanelHeight = 240f;

        [SerializeField] GameManager gameManager;
        [SerializeField] BoardManager board;

        RectTransform canvasRoot;

        // HUD
        Text movesText;
        UiSpring movesSpring;
        Text scoreText;
        UiSpring scoreSpring;
        Text levelText;
        RectTransform objectivesRow;
        readonly List<GoalView> goalViews = new List<GoalView>();
        LevelConfig builtObjectivesFor;
        float displayedScore;
        int lastMoves = -1;

        // Bottom bar
        Image soundIcon;

        // Popup
        GameObject endPopup;
        Text endTitle;
        Text endBody;
        Button endPrimaryButton;
        Text endPrimaryLabel;
        Button endSecondaryButton;
        Text endSecondaryLabel;

        ComboCallout comboCallout;

        /// <summary>The UI pieces for one level goal ("collect 20 rubies").</summary>
        class GoalView
        {
            public GemObjective Objective;
            public Text Count;
            public Image Check;
            public UiSpring Spring;
            public int LastRemaining = -1;
        }

        void Awake()
        {
            if (gameManager == null)
                gameManager = FindAnyObjectByType<GameManager>();
            if (board == null)
                board = FindAnyObjectByType<BoardManager>();

            BuildCanvas();
            BuildHud();
            BuildBottomBar();
            comboCallout = ComboCallout.Create(canvasRoot, UiKit.Font);
            BuildEndPopup();
            TitleScreen.Create(canvasRoot, gameManager); // created last = drawn on top
            EnsureEventSystem();
        }

        void OnEnable()
        {
            if (gameManager != null)
                gameManager.Changed += Refresh;
            if (board != null)
                board.MatchesCleared += OnMatchesCleared;
            GameSettings.Changed += RefreshSoundIcon;
        }

        void OnDisable()
        {
            if (gameManager != null)
                gameManager.Changed -= Refresh;
            if (board != null)
                board.MatchesCleared -= OnMatchesCleared;
            GameSettings.Changed -= RefreshSoundIcon;
        }

        void OnMatchesCleared(MatchClearInfo info)
        {
            comboCallout.Show(info.ComboLevel);
        }

        // ---------------------------------------------------------------- refresh

        void Refresh()
        {
            // Moves: "punch" the number when it goes down, and turn it red when running low.
            int moves = gameManager.MovesLeft;
            if (lastMoves >= 0 && moves < lastMoves)
                movesSpring.Kick(5f);
            lastMoves = moves;
            movesText.text = moves.ToString();
            movesText.color = moves <= 5 ? UiKit.Danger : UiKit.Cream;

            levelText.text = gameManager.CurrentLevel.levelName;

            if (builtObjectivesFor != gameManager.CurrentLevel)
                BuildObjectives(gameManager.CurrentLevel);

            foreach (GoalView goal in goalViews)
            {
                int remaining = gameManager.GetRemaining(goal.Objective);
                if (goal.LastRemaining >= 0 && remaining < goal.LastRemaining)
                    goal.Spring.Kick(remaining == 0 ? 9f : 4f); // a bigger punch when the goal is done
                goal.LastRemaining = remaining;

                goal.Count.text = remaining.ToString();
                goal.Count.enabled = remaining > 0;
                goal.Check.enabled = remaining == 0;
            }

            // A new level starts the score at 0 straight away instead of counting down.
            if (gameManager.Score < displayedScore)
                displayedScore = gameManager.Score;

            RefreshEndPopup();
        }

        void Update()
        {
            // The score "rolls up" towards the real score instead of jumping. Each frame it closes
            // a fraction of the gap; using Exp(-speed * dt) makes that fraction depend on time,
            // not on frame rate, so it rolls at the same speed at 30 FPS or 144 FPS.
            int target = gameManager.Score;
            if (displayedScore < target)
            {
                int before = Mathf.RoundToInt(displayedScore);
                displayedScore = Mathf.Lerp(displayedScore, target, 1f - Mathf.Exp(-8f * Time.unscaledDeltaTime));
                if (target - displayedScore < 1f)
                    displayedScore = target;
                if (Mathf.RoundToInt(displayedScore) != before && Time.frameCount % 4 == 0)
                    scoreSpring.Kick(1.5f);
            }
            scoreText.text = Mathf.RoundToInt(displayedScore).ToString("N0");
        }

        void RefreshEndPopup()
        {
            switch (gameManager.State)
            {
                case GameState.Won:
                    ShowPopup("Level Complete!",
                        $"Score: {gameManager.Score:N0}\n<size=38>includes {gameManager.MoveBonus:N0} bonus for moves left</size>",
                        gameManager.HasNextLevel ? "Next Level" : "Play Again", gameManager.NextLevel,
                        "Replay", gameManager.RestartLevel);
                    break;

                case GameState.Lost:
                    ShowPopup("Out of Moves",
                        $"So close!\nScore: {gameManager.Score:N0}",
                        "Try Again", gameManager.RestartLevel,
                        "Home", gameManager.ShowMenu);
                    break;

                default:
                    endPopup.SetActive(false);
                    break;
            }
        }

        void ShowPopup(string title, string body, string primary, UnityAction primaryAction, string secondary, UnityAction secondaryAction)
        {
            if (endPopup.activeSelf)
                return; // already showing (Refresh runs often); don't restart its entrance animation

            endTitle.text = title;
            endBody.text = body;
            endPrimaryLabel.text = primary;
            endSecondaryLabel.text = secondary;
            SetButtonAction(endPrimaryButton, primaryAction);
            SetButtonAction(endSecondaryButton, secondaryAction);
            endPopup.SetActive(true); // UiPopIn plays the entrance animation in its OnEnable
        }

        static void SetButtonAction(Button button, UnityAction action)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(action);
        }

        void RefreshSoundIcon()
        {
            soundIcon.sprite = UiKit.Sprite(GameSettings.SoundOn ? "icon_sound_on" : "icon_sound_off");
        }

        // ---------------------------------------------------------------- building

        void BuildCanvas()
        {
            var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);

            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.matchWidthOrHeight = 1f; // scale by height, so the top bar is always the same share of the screen

            canvasRoot = (RectTransform)canvasGo.transform;
        }

        void BuildHud()
        {
            // A fixed-width bar centred at the top: on wide screens it stays above the board
            // instead of stretching across the whole window.
            RectTransform hud = UiKit.Box("HUD", canvasRoot, new Vector2(0.5f, 1f), new Vector2(HudWidth, HudPanelHeight));
            hud.pivot = new Vector2(0.5f, 1f);
            hud.anchoredPosition = new Vector2(0f, -60f);

            // Moves (left)
            Image movesPanel = UiKit.Panel("MovesPanel", hud, new Vector2(0f, 0f), new Vector2(0.235f, 1f));
            UiKit.Label("Label", movesPanel.transform, new Vector2(0f, 0.66f), new Vector2(1f, 0.92f), "MOVES", 40, UiKit.Gold);
            movesText = UiKit.Label("Value", movesPanel.transform, new Vector2(0.05f, 0.08f), new Vector2(0.95f, 0.7f), "0", 100, UiKit.Cream);
            movesSpring = movesText.gameObject.AddComponent<UiSpring>();

            // Goals (centre), with the level name on a ribbon across its top edge.
            Image goalsPanel = UiKit.Panel("GoalsPanel", hud, new Vector2(0.255f, 0f), new Vector2(0.745f, 1f));
            objectivesRow = UiKit.Rect("Objectives", goalsPanel.transform, new Vector2(0.04f, 0.05f), new Vector2(0.96f, 0.72f));
            var layout = objectivesRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = 28;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            RectTransform ribbon = UiKit.Box("Ribbon", goalsPanel.transform, new Vector2(0.5f, 1f), new Vector2(440f, 132f), new Vector2(0f, -8f));
            UiKit.AddImage(ribbon, UiKit.Sprite("ribbon"), sliced: true);
            levelText = UiKit.Label("Level", ribbon, new Vector2(0.18f, 0.2f), new Vector2(0.82f, 0.86f), "Level 1", 50, UiKit.Cream);

            // Score (right)
            Image scorePanel = UiKit.Panel("ScorePanel", hud, new Vector2(0.765f, 0f), new Vector2(1f, 1f));
            UiKit.Label("Label", scorePanel.transform, new Vector2(0f, 0.66f), new Vector2(1f, 0.92f), "SCORE", 40, UiKit.Gold);
            scoreText = UiKit.Label("Value", scorePanel.transform, new Vector2(0.07f, 0.1f), new Vector2(0.93f, 0.66f), "0", 72, UiKit.Cream);
            scoreSpring = scoreText.gameObject.AddComponent<UiSpring>();
        }

        void BuildObjectives(LevelConfig level)
        {
            foreach (Transform child in objectivesRow)
                Destroy(child.gameObject);
            goalViews.Clear();

            foreach (GemObjective objective in level.objectives)
            {
                RectTransform entry = UiKit.Rect($"Goal {objective.gemType}", objectivesRow, Vector2.zero, Vector2.one);
                var element = entry.gameObject.AddComponent<LayoutElement>();
                element.preferredWidth = 120;
                element.preferredHeight = 150;

                // The icon and number live inside a "bouncer" that punches when the count changes.
                RectTransform bouncer = UiKit.Rect("Bouncer", entry, Vector2.zero, Vector2.one);
                var spring = bouncer.gameObject.AddComponent<UiSpring>();

                RectTransform iconRect = UiKit.Rect("Icon", bouncer, new Vector2(0.1f, 0.34f), new Vector2(0.9f, 1f));
                UiKit.AddImage(iconRect, GemSpriteFactory.GetGemSprite(objective.gemType)).preserveAspect = true;

                Text count = UiKit.Label("Count", bouncer, new Vector2(0f, -0.04f), new Vector2(1f, 0.4f), objective.amount.ToString(), 52, UiKit.Cream);

                RectTransform checkRect = UiKit.Box("Check", bouncer, new Vector2(0.5f, 0.17f), new Vector2(76f, 76f));
                Image check = UiKit.AddImage(checkRect, UiKit.Sprite("icon_check"));
                check.enabled = false;

                goalViews.Add(new GoalView { Objective = objective, Count = count, Check = check, Spring = spring });
            }

            builtObjectivesFor = level;
        }

        void BuildBottomBar()
        {
            const float size = 128f;
            const float y = 92f;
            var anchor = new Vector2(0.5f, 0f);
            UiKit.IconButton("HomeButton", canvasRoot, anchor, size, "icon_home", () => gameManager.ShowMenu(), out _, new Vector2(-170f, y));
            UiKit.IconButton("SoundButton", canvasRoot, anchor, size, "icon_sound_on", () => GameSettings.SoundOn = !GameSettings.SoundOn,
                out soundIcon, new Vector2(0f, y));
            UiKit.IconButton("RestartButton", canvasRoot, anchor, size, "icon_restart", () => gameManager.RestartLevel(), out _, new Vector2(170f, y));
            RefreshSoundIcon();
        }

        void BuildEndPopup()
        {
            // A dark full-screen overlay. It also blocks taps to things behind it.
            endPopup = UiKit.Rect("EndPopup", canvasRoot, Vector2.zero, Vector2.one).gameObject;
            Image overlay = UiKit.AddImage((RectTransform)endPopup.transform, null, tint: new Color(0.05f, 0.02f, 0.1f, 0.7f));
            overlay.raycastTarget = true;

            // The box pops in with a bounce every time the popup is shown (see UiPopIn).
            RectTransform box = UiKit.Box("Box", endPopup.transform, new Vector2(0.5f, 0.5f), new Vector2(840f, 760f));
            box.gameObject.AddComponent<CanvasGroup>();
            box.gameObject.AddComponent<UiPopIn>().Configure(duration: 0.4f, delay: 0.05f, startScale: 0.5f);
            UiKit.AddImage(UiKit.Rect("Panel", box, Vector2.zero, Vector2.one), UiKit.Sprite("panel"), sliced: true);

            RectTransform ribbon = UiKit.Box("Ribbon", box, new Vector2(0.5f, 1f), new Vector2(820f, 190f), new Vector2(0f, -10f));
            UiKit.AddImage(ribbon, UiKit.Sprite("ribbon"), sliced: true);
            endTitle = UiKit.Label("Title", ribbon, new Vector2(0.15f, 0.22f), new Vector2(0.85f, 0.86f), "", 74, UiKit.Cream);

            endBody = UiKit.Label("Body", box, new Vector2(0.08f, 0.5f), new Vector2(0.92f, 0.78f), "", 60, UiKit.Cream);
            endBody.supportRichText = true;

            endPrimaryButton = UiKit.TextButton("PrimaryButton", box, new Vector2(0.5f, 0f), new Vector2(560f, 150f), "", "button_green", null,
                new Vector2(0f, 270f));
            endPrimaryLabel = endPrimaryButton.GetComponentInChildren<Text>();

            endSecondaryButton = UiKit.TextButton("SecondaryButton", box, new Vector2(0.5f, 0f), new Vector2(420f, 120f), "", "button_purple", null,
                new Vector2(0f, 110f));
            endSecondaryLabel = endSecondaryButton.GetComponentInChildren<Text>();

            endPopup.SetActive(false);
        }

        /// <summary>Buttons only work if the scene has an EventSystem, so make sure there is one.</summary>
        static void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null)
                return;

            var go = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }
    }
}
