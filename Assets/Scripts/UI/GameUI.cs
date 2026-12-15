using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GemKingdom
{
    /// <summary>
    /// Builds and updates the on-screen UI:
    ///   - top bar: moves left, level goals, score
    ///   - bottom: restart button
    ///   - popup when the level is won or lost
    ///   - combo callouts ("Great!") when the board reports a big moment
    ///
    /// The UI is created from code so the project works without any prefabs. Once you're
    /// comfortable with Unity's UI tools, a great exercise is to rebuild this as a prefab
    /// in the editor and just keep the Refresh() logic here.
    /// </summary>
    public class GameUI : MonoBehaviour
    {
        // The canvas is designed for a 1080x1920 (portrait phone) screen and scales from there.
        static readonly Vector2 ReferenceResolution = new Vector2(1080, 1920);
        const float HudHeight = 300f;

        static readonly Color PanelColor = new Color(0.10f, 0.07f, 0.22f, 0.85f);
        static readonly Color Gold = new Color(1f, 0.84f, 0.35f);
        static readonly Color ButtonGreen = new Color(0.25f, 0.72f, 0.35f);
        static readonly Color ButtonPurple = new Color(0.45f, 0.30f, 0.75f);

        [SerializeField] GameManager gameManager;
        [SerializeField] BoardManager board;

        Font font;
        RectTransform canvasRoot;
        Text movesText;
        Text scoreText;
        Text levelText;
        RectTransform objectivesRow;
        readonly List<(GemObjective objective, Text label)> objectiveLabels = new List<(GemObjective, Text)>();
        LevelConfig builtObjectivesFor;

        GameObject endPopup;
        Text endTitle;
        Text endBody;
        Button endPrimaryButton;
        Text endPrimaryLabel;
        Button endSecondaryButton;
        ComboCallout comboCallout;

        void Awake()
        {
            if (gameManager == null)
                gameManager = FindAnyObjectByType<GameManager>();
            if (board == null)
                board = FindAnyObjectByType<BoardManager>();

            // The logo's font (Lilita One). Anything inside a folder called "Resources" can be
            // loaded by name like this. If it's missing, fall back to Unity's built-in font.
            font = Resources.Load<Font>("Fonts/LilitaOne-Regular");
            if (font == null)
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
                font = Font.CreateDynamicFontFromOSFont("Arial", 32);

            BuildCanvas();
            BuildHud();
            BuildRestartButton();
            comboCallout = ComboCallout.Create(canvasRoot, font); // under the popup, so it never covers it
            BuildEndPopup();
            EnsureEventSystem();
        }

        void OnEnable()
        {
            if (gameManager != null)
                gameManager.Changed += Refresh;
            if (board != null)
                board.MatchesCleared += OnMatchesCleared;
        }

        void OnDisable()
        {
            if (gameManager != null)
                gameManager.Changed -= Refresh;
            if (board != null)
                board.MatchesCleared -= OnMatchesCleared;
        }

        void OnMatchesCleared(MatchClearInfo info)
        {
            comboCallout.Show(info.ComboLevel);
        }

        // ---------------------------------------------------------------- refresh

        void Refresh()
        {
            movesText.text = gameManager.MovesLeft.ToString();
            movesText.color = gameManager.MovesLeft <= 5 ? new Color(1f, 0.45f, 0.45f) : Color.white;
            scoreText.text = gameManager.Score.ToString("N0");
            levelText.text = gameManager.CurrentLevel.levelName;

            if (builtObjectivesFor != gameManager.CurrentLevel)
                BuildObjectives(gameManager.CurrentLevel);

            foreach (var (objective, label) in objectiveLabels)
            {
                int remaining = gameManager.GetRemaining(objective);
                label.text = remaining > 0 ? remaining.ToString() : "Done!";
                label.color = remaining > 0 ? Color.white : new Color(0.5f, 1f, 0.55f);
            }

            RefreshEndPopup();
        }

        void RefreshEndPopup()
        {
            switch (gameManager.State)
            {
                case GameState.Won:
                    endPopup.SetActive(true);
                    endTitle.text = "Level Complete!";
                    endTitle.color = Gold;
                    endBody.text = $"Score: {gameManager.Score:N0}\n(includes {gameManager.MoveBonus:N0} bonus for moves left)";
                    endPrimaryLabel.text = gameManager.HasNextLevel ? "Next Level" : "Play Again from Level 1";
                    SetButtonAction(endPrimaryButton, gameManager.NextLevel);
                    endSecondaryButton.gameObject.SetActive(true);
                    break;

                case GameState.Lost:
                    endPopup.SetActive(true);
                    endTitle.text = "Out of Moves";
                    endTitle.color = new Color(1f, 0.55f, 0.55f);
                    endBody.text = $"So close! Score: {gameManager.Score:N0}";
                    endPrimaryLabel.text = "Try Again";
                    SetButtonAction(endPrimaryButton, gameManager.RestartLevel);
                    endSecondaryButton.gameObject.SetActive(false);
                    break;

                default:
                    endPopup.SetActive(false);
                    break;
            }
        }

        static void SetButtonAction(Button button, UnityAction action)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(action);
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
            RectTransform hud = CreateRect("HUD", canvasRoot, new Vector2(0, 1), new Vector2(1, 1));
            hud.pivot = new Vector2(0.5f, 1f);
            hud.offsetMin = new Vector2(20, -HudHeight - 20);
            hud.offsetMax = new Vector2(-20, -20);

            // Moves (left)
            Image movesPanel = CreatePanel("MovesPanel", hud, new Vector2(0f, 0f), new Vector2(0.24f, 1f), PanelColor);
            CreateText("Label", movesPanel.transform, new Vector2(0, 0.66f), new Vector2(1, 0.95f), "MOVES", 40, Gold);
            movesText = CreateText("Value", movesPanel.transform, new Vector2(0, 0.05f), new Vector2(1, 0.68f), "0", 110, Color.white);

            // Level name + goals (centre)
            Image goalsPanel = CreatePanel("GoalsPanel", hud, new Vector2(0.26f, 0f), new Vector2(0.74f, 1f), PanelColor);
            levelText = CreateText("Level", goalsPanel.transform, new Vector2(0, 0.74f), new Vector2(1, 0.96f), "Level 1", 44, Gold);
            objectivesRow = CreateRect("Objectives", goalsPanel.transform, new Vector2(0.03f, 0.04f), new Vector2(0.97f, 0.74f));
            var layout = objectivesRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = 24;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            // Score (right)
            Image scorePanel = CreatePanel("ScorePanel", hud, new Vector2(0.76f, 0f), new Vector2(1f, 1f), PanelColor);
            CreateText("Label", scorePanel.transform, new Vector2(0, 0.66f), new Vector2(1, 0.95f), "SCORE", 40, Gold);
            scoreText = CreateText("Value", scorePanel.transform, new Vector2(0.04f, 0.05f), new Vector2(0.96f, 0.68f), "0", 80, Color.white);
        }

        void BuildObjectives(LevelConfig level)
        {
            foreach (Transform child in objectivesRow)
                Destroy(child.gameObject);
            objectiveLabels.Clear();

            foreach (GemObjective objective in level.objectives)
            {
                RectTransform entry = CreateRect($"Goal {objective.gemType}", objectivesRow, Vector2.zero, Vector2.one);
                var element = entry.gameObject.AddComponent<LayoutElement>();
                element.preferredWidth = 130;
                element.preferredHeight = 190;

                RectTransform iconRect = CreateRect("Icon", entry, new Vector2(0.05f, 0.36f), new Vector2(0.95f, 1f));
                var icon = iconRect.gameObject.AddComponent<Image>();
                icon.sprite = GemSpriteFactory.GetGemSprite(objective.gemType);
                icon.preserveAspect = true;
                icon.raycastTarget = false;

                Text label = CreateText("Count", entry, new Vector2(0f, 0f), new Vector2(1f, 0.38f), objective.amount.ToString(), 54, Color.white);
                objectiveLabels.Add((objective, label));
            }

            builtObjectivesFor = level;
        }

        void BuildRestartButton()
        {
            Button button = CreateButton("RestartButton", canvasRoot, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), "Restart", ButtonPurple,
                () => gameManager.RestartLevel());
            var rect = (RectTransform)button.transform;
            rect.pivot = new Vector2(0.5f, 0f);
            rect.sizeDelta = new Vector2(300, 90);
            rect.anchoredPosition = new Vector2(0, 25);
        }

        void BuildEndPopup()
        {
            // A dark full-screen overlay (it also blocks clicks to things behind it).
            endPopup = CreatePanel("EndPopup", canvasRoot, Vector2.zero, Vector2.one, new Color(0, 0, 0, 0.65f)).gameObject;
            var overlay = endPopup.GetComponent<Image>();
            overlay.sprite = null;
            overlay.type = Image.Type.Simple;

            Image box = CreatePanel("Box", endPopup.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(0.18f, 0.12f, 0.36f, 0.97f));
            ((RectTransform)box.transform).sizeDelta = new Vector2(800, 700);

            endTitle = CreateText("Title", box.transform, new Vector2(0.05f, 0.74f), new Vector2(0.95f, 0.95f), "", 80, Gold);
            endBody = CreateText("Body", box.transform, new Vector2(0.05f, 0.47f), new Vector2(0.95f, 0.74f), "", 44, Color.white);

            endPrimaryButton = CreateButton("PrimaryButton", box.transform, new Vector2(0.12f, 0.26f), new Vector2(0.88f, 0.42f), "", ButtonGreen, null);
            endPrimaryLabel = endPrimaryButton.GetComponentInChildren<Text>();

            endSecondaryButton = CreateButton("ReplayButton", box.transform, new Vector2(0.25f, 0.06f), new Vector2(0.75f, 0.2f), "Replay Level", ButtonPurple,
                () => gameManager.RestartLevel());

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

        // ---------------------------------------------------------------- small UI helpers

        static RectTransform CreateRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }

        static Image CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            RectTransform rect = CreateRect(name, parent, anchorMin, anchorMax);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = GemSpriteFactory.RoundedSquare;
            image.type = Image.Type.Sliced;
            image.color = color;
            return image;
        }

        Text CreateText(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, string content, int fontSize, Color color)
        {
            RectTransform rect = CreateRect(name, parent, anchorMin, anchorMax);
            var text = rect.gameObject.AddComponent<Text>();
            text.font = font;
            text.text = content;
            text.fontSize = fontSize;
            text.fontStyle = FontStyle.Bold;
            text.color = color;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            // Shrink the text automatically if it doesn't fit (e.g. narrow phone screens).
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 12;
            text.resizeTextMaxSize = fontSize;
            text.gameObject.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.5f);
            return text;
        }

        Button CreateButton(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, string label, Color color, UnityAction onClick)
        {
            Image image = CreatePanel(name, parent, anchorMin, anchorMax, color);
            var button = image.gameObject.AddComponent<Button>();
            if (onClick != null)
                button.onClick.AddListener(onClick);
            CreateText("Label", image.transform, Vector2.zero, Vector2.one, label, 48, Color.white);
            return button;
        }
    }
}
