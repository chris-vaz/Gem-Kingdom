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
    ///   - effects over the board: collected goal gems flying to their counter (GoalFlyer),
    ///     "+120" score popups (FloatingScore), the "Only 3 moves left!" banner (MovesWarning)
    ///   - combo callouts ("Great!") when the board reports a big moment
    ///   - a "HARD LEVEL" / "SUPER HARD" badge under the goals on hard levels
    ///   - the level intro popup (level number, difficulty, goals, moves, Play!)
    ///   - the popup when a level is won (star celebration, win streak) or lost (+5 moves)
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
        const float WinRevealDelay = 0.35f;   // pause between the last goal gem landing and the win popup
        const float HeartbeatInterval = 0.65f; // the moves counter's pulse on the last few moves
        const float ScoreCountDelay = 0.4f;    // the win popup's score starts rolling up after this...
        const float ScoreCountTime = 1.1f;     // ...and takes this long to reach the final score

        [SerializeField] GameManager gameManager;
        [SerializeField] BoardManager board;

        RectTransform canvasRoot;

        // HUD
        Text movesText;
        UiSpring movesSpring;
        Text scoreText;
        UiSpring scoreSpring;
        Text levelText;
        Image hudBadge;
        Text hudBadgeText;
        RectTransform objectivesRow;
        readonly List<GoalView> goalViews = new List<GoalView>();
        LevelConfig builtObjectivesFor;
        float displayedScore;
        int lastMoves = -1;

        // Bottom bar
        Image soundIcon;

        // Effects layer (flying gems, score popups, warning banner): above the HUD, below popups
        RectTransform fxLayer;
        MovesWarning movesWarning;
        int flyersInFlight;
        int flyerGeneration;    // goes up each time the goals are rebuilt, so old flyers are ignored
        int launchFrame = -1;
        int launchIndex;
        float lastArrivalTime;
        float wonTime;
        float nextHeartbeat;

        // Popup
        GameObject endPopup;
        RectTransform endRibbon;
        WinCelebration celebration;
        string winStreakLine = "";
        float scoreCountStart = -1f; // when the win score starts rolling up; -1 = not counting
        Text endTitle;
        Text endBody;
        Button endPrimaryButton;
        Text endPrimaryLabel;
        Button endSecondaryButton;
        Text endSecondaryLabel;

        // Level intro popup ("Level 12: collect these gems in 22 moves")
        GameObject introPopup;
        Text introTitle;
        Image introBadge;
        Text introBadgeText;
        RectTransform introGoalsRow;
        Text introMovesText;

        ComboCallout comboCallout;

        /// <summary>The UI pieces for one level goal ("collect 20 rubies").</summary>
        class GoalView
        {
            public GemObjective Objective;
            public RectTransform Icon;  // where flying gems land
            public int InFlight;        // gems on their way here: the counter waits for them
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
            fxLayer = UiKit.Rect("Effects", canvasRoot, Vector2.zero, Vector2.one);
            movesWarning = MovesWarning.Create(fxLayer);
            comboCallout = ComboCallout.Create(canvasRoot, UiKit.Font);
            BuildEndPopup();
            BuildIntroPopup();
            TitleScreen.Create(canvasRoot, gameManager); // created last = drawn on top
            EnsureEventSystem();
        }

        void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.Changed += Refresh;
                gameManager.StateChanged += OnStateChanged;
                gameManager.GoalGemCollected += OnGoalGemCollected;
                gameManager.LowMovesReached += OnLowMovesReached;
            }
            if (board != null)
                board.MatchesCleared += OnMatchesCleared;
            GameSettings.Changed += RefreshSoundIcon;
        }

        void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.Changed -= Refresh;
                gameManager.StateChanged -= OnStateChanged;
                gameManager.GoalGemCollected -= OnGoalGemCollected;
                gameManager.LowMovesReached -= OnLowMovesReached;
            }
            if (board != null)
                board.MatchesCleared -= OnMatchesCleared;
            GameSettings.Changed -= RefreshSoundIcon;
        }

        void OnMatchesCleared(MatchClearInfo info)
        {
            comboCallout.Show(info.ComboLevel);
            FloatingScore.Show(fxLayer, WorldToCanvas(info.Center) + new Vector2(0f, 30f), info.Points, info.Cascade);
        }

        void OnStateChanged(GameState state)
        {
            if (state == GameState.Won)
                wonTime = Time.unscaledTime;
            if (state != GameState.Playing)
                movesWarning.Hide();
            Refresh();
        }

        void OnLowMovesReached(int movesLeft)
        {
            movesWarning.Show(movesLeft);
            movesSpring.Kick(9f);
        }

        // ---------------------------------------------------------------- goal gems flying in

        /// <summary>
        /// A goal gem was collected: launch a copy of it from the board to its goal counter.
        /// The counter shows "remaining + still flying", so it only ticks down when a gem lands.
        /// </summary>
        void OnGoalGemCollected(GemType type, Vector3 worldPosition)
        {
            GoalView goal = goalViews.Find(g => g.Objective.gemType == type);
            if (goal == null)
                return;

            // Gems collected in the same frame leave one after another, a few hundredths of a
            // second apart, so they stream into the counter like a little parade.
            launchIndex = Time.frameCount == launchFrame ? launchIndex + 1 : 0;
            launchFrame = Time.frameCount;

            goal.InFlight++;
            flyersInFlight++;
            int generation = flyerGeneration;
            GoalFlyer.Launch(fxLayer, GemSpriteFactory.GetGemSprite(type), WorldToCanvas(worldPosition), GemSizeOnCanvas(),
                goal.Icon, 0.035f * launchIndex, () => OnFlyerArrived(goal, generation));
        }

        void OnFlyerArrived(GoalView goal, int generation)
        {
            if (generation != flyerGeneration)
                return; // it belonged to a level that's already gone

            goal.InFlight = Mathf.Max(0, goal.InFlight - 1);
            flyersInFlight = Mathf.Max(0, flyersInFlight - 1);
            lastArrivalTime = Time.unscaledTime;
            Refresh();
        }

        /// <summary>
        /// Converts a world position (on the board) into a position on the effects layer.
        /// World -> screen pixels (the camera) -> canvas units (the canvas scaler).
        /// </summary>
        Vector2 WorldToCanvas(Vector3 worldPosition)
        {
            Camera cam = Camera.main;
            if (cam == null)
                return Vector2.zero;
            Vector2 screen = cam.WorldToScreenPoint(worldPosition);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(fxLayer, screen, null, out Vector2 local);
            return local;
        }

        /// <summary>How big one gem looks on screen, in canvas units (one cell, minus the gap).</summary>
        float GemSizeOnCanvas()
        {
            float cell = WorldToCanvas(board.CellToWorld(1, 0)).x - WorldToCanvas(board.CellToWorld(0, 0)).x;
            return cell * 0.86f;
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
            ApplyBadge(hudBadge, hudBadgeText, gameManager.CurrentLevel.difficulty);

            if (builtObjectivesFor != gameManager.CurrentLevel)
                BuildObjectives(gameManager.CurrentLevel);

            foreach (GoalView goal in goalViews)
            {
                // Gems still flying haven't "arrived" yet, so the counter doesn't count them yet.
                int shown = gameManager.GetRemaining(goal.Objective) + goal.InFlight;
                if (goal.LastRemaining >= 0 && shown < goal.LastRemaining)
                    goal.Spring.Kick(shown == 0 ? 9f : 4f); // a bigger punch when the goal is done
                goal.LastRemaining = shown;

                goal.Count.text = shown.ToString();
                goal.Count.enabled = shown > 0;
                goal.Check.enabled = shown == 0;
            }

            // A new level starts the score at 0 straight away instead of counting down.
            if (gameManager.Score < displayedScore)
                displayedScore = gameManager.Score;

            RefreshEndPopup();
            RefreshIntroPopup();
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

            // Heartbeat: on the last few moves the moves counter keeps pulsing, like a pulse
            // speeding up in a tense film scene. It stops when the level ends.
            int moves = gameManager.MovesLeft;
            if (gameManager.IsPlaying && moves > 0 && moves <= gameManager.LowMovesWarning && Time.unscaledTime >= nextHeartbeat)
            {
                movesSpring.Kick(3.5f);
                nextHeartbeat = Time.unscaledTime + HeartbeatInterval;
            }

            // The win popup waits until the last goal gem has landed in its counter.
            if (gameManager.State == GameState.Won && !endPopup.activeSelf)
                RefreshEndPopup();

            // Reward count-up: the win popup's score rolls up from 0 while the stars pop in,
            // fast at first and slowing as it lands (ease-out), like a slot machine settling.
            if (scoreCountStart >= 0f && endPopup.activeSelf && Time.unscaledTime >= scoreCountStart)
            {
                float t = (Time.unscaledTime - scoreCountStart) / ScoreCountTime;
                endBody.text = WinBody(Mathf.RoundToInt(gameManager.Score * Easing.EaseOutCubic(t)));
                if (t >= 1f)
                    scoreCountStart = -1f;
            }
        }

        void RefreshEndPopup()
        {
            switch (gameManager.State)
            {
                case GameState.Won:
                {
                    // Let the last goal gems land in their counters first, then celebrate.
                    float settled = Mathf.Max(wonTime, lastArrivalTime) + WinRevealDelay;
                    if (flyersInFlight > 0 || Time.unscaledTime < settled)
                        return; // Update() calls us again until it's time

                    // A win streak gives players something to protect: "just one more" to keep it going.
                    int streak = PlayerProgress.WinStreak;
                    winStreakLine = streak >= 2 ? $"\n<color=#FFD34A>Win streak: {streak}!</color>" : "";
                    bool shown = ShowPopup("Level Complete!", WinBody(0),
                        $"Level {gameManager.CurrentLevelNumber + 1}", gameManager.NextLevel,
                        "Home", gameManager.ShowMenu, celebrate: true);
                    if (shown)
                        scoreCountStart = Time.unscaledTime + ScoreCountDelay; // Update() rolls the score up
                    break;
                }

                case GameState.Lost when gameManager.CanContinue:
                {
                    // The near-miss: show how close they are and offer a way to finish.
                    // Only say "so close" when it's true; players notice when a game exaggerates.
                    int left = gameManager.TotalRemaining;
                    bool close = left <= Mathf.Max(6, gameManager.CurrentLevel.TotalGoalGems / 5);
                    string status = close ? $"So close!\nOnly {left} left!" : $"{left} gems to go.\nYou can still do it!";
                    int streak = PlayerProgress.WinStreak;
                    string keep = streak >= 2 ? $"\n<size=40><color=#FFD34A>Keep your {streak}-win streak!</color></size>" : "";
                    ShowPopup("Out of Moves",
                        status + keep,
                        $"+{gameManager.ExtraMovesOnContinue} Moves", gameManager.ContinueWithExtraMoves,
                        "Try Again", gameManager.RestartLevel);
                    break;
                }

                case GameState.Lost:
                    ShowPopup("Out of Moves",
                        $"Nice try!\nScore: {gameManager.Score:N0}",
                        "Try Again", gameManager.RestartLevel,
                        "Home", gameManager.ShowMenu);
                    break;

                default:
                    if (endPopup.activeSelf)
                    {
                        if (celebration != null)
                            celebration.Stop(); // hide the stars, ready to replay next win
                        endPopup.SetActive(false);
                    }
                    break;
            }
        }

        string WinBody(int score) =>
            $"Score: {score:N0}\n<size=38>includes {gameManager.MoveBonus:N0} bonus for moves left</size>{winStreakLine}";

        /// <summary>Shows the end-of-level popup. Returns false if it was already showing.</summary>
        bool ShowPopup(string title, string body, string primary, UnityAction primaryAction, string secondary, UnityAction secondaryAction,
            bool celebrate = false)
        {
            if (endPopup.activeSelf)
                return false; // already showing (Refresh runs often); don't restart its entrance animation
            scoreCountStart = -1f; // no count-up unless the caller asks for one

            endTitle.text = title;
            endBody.text = body;
            endPrimaryLabel.text = primary;
            endSecondaryLabel.text = secondary;
            SetButtonAction(endPrimaryButton, primaryAction);
            SetButtonAction(endSecondaryButton, secondaryAction);

            // A win gets the star celebration (its own ribbon + stars) instead of the plain ribbon title.
            endRibbon.gameObject.SetActive(!celebrate);
            celebration.gameObject.SetActive(celebrate);

            endPopup.SetActive(true); // UiPopIn plays the entrance animation in its OnEnable
            if (celebrate)
                celebration.Play(gameManager.StarsEarned, $"LEVEL {gameManager.CurrentLevelNumber} COMPLETE!");
            return true;
        }

        void RefreshIntroPopup()
        {
            if (gameManager.State != GameState.LevelIntro)
            {
                introPopup.SetActive(false);
                return;
            }
            if (introPopup.activeSelf)
                return;

            LevelConfig level = gameManager.CurrentLevel;
            introTitle.text = level.levelName;
            ApplyBadge(introBadge, introBadgeText, level.difficulty);
            introMovesText.text = $"in {level.moves} moves";

            // One gem icon + amount per goal. Each pops in a little after the previous one.
            foreach (Transform child in introGoalsRow)
                Destroy(child.gameObject);
            for (int i = 0; i < level.objectives.Count; i++)
            {
                GemObjective objective = level.objectives[i];
                RectTransform entry = UiKit.Rect($"Goal {objective.gemType}", introGoalsRow, Vector2.zero, Vector2.one);
                var element = entry.gameObject.AddComponent<LayoutElement>();
                element.preferredWidth = 170;
                element.preferredHeight = 200;

                RectTransform popper = UiKit.Rect("Popper", entry, Vector2.zero, Vector2.one);
                popper.gameObject.AddComponent<CanvasGroup>();
                popper.gameObject.AddComponent<UiPopIn>().Configure(duration: 0.35f, delay: 0.3f + 0.12f * i, startScale: 0.3f);

                RectTransform iconRect = UiKit.Rect("Icon", popper, new Vector2(0.08f, 0.3f), new Vector2(0.92f, 1f));
                UiKit.AddImage(iconRect, GemSpriteFactory.GetGemSprite(objective.gemType)).preserveAspect = true;
                UiKit.Label("Amount", popper, new Vector2(0f, -0.04f), new Vector2(1f, 0.34f), objective.amount.ToString(), 60, UiKit.Cream);
            }

            introPopup.SetActive(true);
            if (LevelDifficultyInfo.ShowsBadge(level.difficulty))
                introBadge.GetComponent<UiSpring>().Kick(10f); // a warning wobble
        }

        /// <summary>Shows the "HARD LEVEL" / "SUPER HARD" badge, or hides it for easy and medium levels.</summary>
        static void ApplyBadge(Image badge, Text label, LevelDifficulty difficulty)
        {
            bool show = LevelDifficultyInfo.ShowsBadge(difficulty);
            badge.gameObject.SetActive(show);
            if (!show)
                return;

            // Super hard uses the purple button art as it is; hard tints the gold art red.
            bool super = difficulty == LevelDifficulty.SuperHard;
            badge.sprite = UiKit.Sprite(super ? "button_purple" : "button_gold");
            badge.color = super ? Color.white : new Color(1f, 0.42f, 0.38f);
            label.text = LevelDifficultyInfo.Label(difficulty);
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

            // "HARD LEVEL" badge, hanging just below the goals panel (hidden on easy and medium levels).
            RectTransform badgeRect = UiKit.Box("DifficultyBadge", goalsPanel.transform, new Vector2(0.5f, 0f), new Vector2(280f, 68f), new Vector2(0f, -30f));
            hudBadge = UiKit.AddImage(badgeRect, UiKit.Sprite("button_gold"), sliced: true);
            hudBadgeText = UiKit.Label("Label", badgeRect, new Vector2(0.06f, 0.12f), new Vector2(0.94f, 0.96f), "", 34, UiKit.Cream);
            hudBadge.gameObject.SetActive(false);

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

            // Any gems still flying belong to the old goals: forget them.
            flyerGeneration++;
            flyersInFlight = 0;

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

                goalViews.Add(new GoalView { Objective = objective, Icon = iconRect, Count = count, Check = check, Spring = spring });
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

            endRibbon = UiKit.Box("Ribbon", box, new Vector2(0.5f, 1f), new Vector2(820f, 190f), new Vector2(0f, -10f));
            UiKit.AddImage(endRibbon, UiKit.Sprite("ribbon"), sliced: true);
            endTitle = UiKit.Label("Title", endRibbon, new Vector2(0.15f, 0.22f), new Vector2(0.85f, 0.86f), "", 74, UiKit.Cream);

            endBody = UiKit.Label("Body", box, new Vector2(0.08f, 0.5f), new Vector2(0.92f, 0.78f), "", 60, UiKit.Cream);
            endBody.supportRichText = true;

            endPrimaryButton = UiKit.TextButton("PrimaryButton", box, new Vector2(0.5f, 0f), new Vector2(560f, 150f), "", "button_green", null,
                new Vector2(0f, 270f));
            endPrimaryLabel = endPrimaryButton.GetComponentInChildren<Text>();

            endSecondaryButton = UiKit.TextButton("SecondaryButton", box, new Vector2(0.5f, 0f), new Vector2(420f, 120f), "", "button_purple", null,
                new Vector2(0f, 110f));
            endSecondaryLabel = endSecondaryButton.GetComponentInChildren<Text>();

            // The star celebration (designed in Rive, played by WinCelebration): its 720x640
            // "artboard" is scaled 1.25x to 900x800. Its top edge sits 560 units above the box, so
            // its ribbon lands where the plain ribbon was and the stars rise above the panel.
            celebration = WinCelebration.Create(box, 1.25f, new Vector2(0f, 560f));
            celebration.gameObject.SetActive(false);

            endPopup.SetActive(false);
        }

        /// <summary>
        /// The popup shown before each level: its number, a difficulty warning on hard levels,
        /// the goals and the move count, and a big Play! button. Commercial match-3 games all do
        /// this: it sets a clear, short goal ("collect these") before the player starts.
        /// </summary>
        void BuildIntroPopup()
        {
            introPopup = UiKit.Rect("IntroPopup", canvasRoot, Vector2.zero, Vector2.one).gameObject;
            Image overlay = UiKit.AddImage((RectTransform)introPopup.transform, null, tint: new Color(0.05f, 0.02f, 0.1f, 0.55f));
            overlay.raycastTarget = true;

            RectTransform box = UiKit.Box("Box", introPopup.transform, new Vector2(0.5f, 0.5f), new Vector2(820f, 800f));
            box.gameObject.AddComponent<CanvasGroup>();
            box.gameObject.AddComponent<UiPopIn>().Configure(duration: 0.4f, delay: 0.1f, startScale: 0.5f);
            UiKit.AddImage(UiKit.Rect("Panel", box, Vector2.zero, Vector2.one), UiKit.Sprite("panel"), sliced: true);

            RectTransform ribbon = UiKit.Box("Ribbon", box, new Vector2(0.5f, 1f), new Vector2(800f, 190f), new Vector2(0f, -10f));
            UiKit.AddImage(ribbon, UiKit.Sprite("ribbon"), sliced: true);
            introTitle = UiKit.Label("Title", ribbon, new Vector2(0.15f, 0.22f), new Vector2(0.85f, 0.86f), "", 80, UiKit.Cream);

            RectTransform badgeRect = UiKit.Box("DifficultyBadge", box, new Vector2(0.5f, 1f), new Vector2(380f, 84f), new Vector2(0f, -205f));
            introBadge = UiKit.AddImage(badgeRect, UiKit.Sprite("button_gold"), sliced: true);
            introBadgeText = UiKit.Label("Label", badgeRect, new Vector2(0.06f, 0.14f), new Vector2(0.94f, 0.96f), "", 50, UiKit.Cream);
            badgeRect.gameObject.AddComponent<UiSpring>();

            UiKit.Label("Collect", box, new Vector2(0.1f, 0.6f), new Vector2(0.9f, 0.68f), "Collect", 48, UiKit.Gold);

            introGoalsRow = UiKit.Rect("Goals", box, new Vector2(0.06f, 0.36f), new Vector2(0.94f, 0.6f));
            var layout = introGoalsRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = 30;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            introMovesText = UiKit.Label("Moves", box, new Vector2(0.1f, 0.27f), new Vector2(0.9f, 0.36f), "", 48, UiKit.Cream);

            UiKit.TextButton("PlayButton", box, new Vector2(0.5f, 0f), new Vector2(520f, 150f), "Play!", "button_green",
                () => gameManager.BeginPlay(), new Vector2(0f, 120f));

            introPopup.SetActive(false);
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
