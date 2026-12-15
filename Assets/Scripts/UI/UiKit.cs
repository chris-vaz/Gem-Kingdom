using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GemKingdom
{
    /// <summary>
    /// The game's UI "toolkit": the colour palette, the font, the UI sprites, and helpers that
    /// build styled panels, text and buttons. Every screen (HUD, popups, title screen) builds its
    /// UI through here, so they all look like they belong to the same game.
    ///
    /// The sprites live in Assets/Resources/UI. They were drawn in the same style as the logo
    /// (dark purple outlines, gold rims, glossy highlights). Their import settings make them
    /// "9-sliced": the corners keep their shape while the middle stretches to any size.
    /// </summary>
    public static class UiKit
    {
        // ---------------------------------------------------------------- palette (from the logo)

        public static readonly Color Ink = new Color32(0x2A, 0x0E, 0x4A, 0xFF);     // dark purple outlines
        public static readonly Color Gold = new Color32(0xFF, 0xD3, 0x4A, 0xFF);    // labels, highlights
        public static readonly Color Cream = new Color32(0xFF, 0xF4, 0xD6, 0xFF);   // main text
        public static readonly Color Danger = new Color32(0xFF, 0x6B, 0x6B, 0xFF);  // "few moves left"

        // ---------------------------------------------------------------- font and sprites

        static Font font;
        static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

        /// <summary>Lilita One (the logo font), or Unity's built-in font if it's missing.</summary>
        public static Font Font
        {
            get
            {
                if (font == null)
                    font = Resources.Load<Font>("Fonts/LilitaOne-Regular");
                if (font == null)
                    font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return font;
            }
        }

        /// <summary>
        /// Loads a sprite from Assets/Resources/UI by file name (without ".png").
        /// Falls back to a plain rounded square so a missing file never breaks the game.
        /// </summary>
        public static Sprite Sprite(string name)
        {
            if (sprites.TryGetValue(name, out Sprite sprite) && sprite != null)
                return sprite;

            sprite = Resources.Load<Sprite>("UI/" + name);
            if (sprite == null)
            {
                Debug.LogWarning($"UiKit: sprite 'UI/{name}' not found, using a placeholder.");
                sprite = GemSpriteFactory.RoundedSquare;
            }
            sprites[name] = sprite;
            return sprite;
        }

        // ---------------------------------------------------------------- layout helpers

        /// <summary>
        /// A new empty UI rectangle stretched between two anchors.
        /// Anchors are fractions of the parent: (0,0) = bottom-left, (1,1) = top-right.
        /// </summary>
        public static RectTransform Rect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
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

        /// <summary>A UI rectangle of a fixed size, placed at an anchor point of its parent.</summary>
        public static RectTransform Box(string name, Transform parent, Vector2 anchor, Vector2 size, Vector2 offset = default)
        {
            RectTransform rect = Rect(name, parent, anchor, anchor);
            rect.sizeDelta = size;
            rect.anchoredPosition = offset;
            return rect;
        }

        /// <summary>Adds an Image showing a sprite. Sliced = stretch with 9-slicing.</summary>
        public static Image AddImage(RectTransform rect, Sprite sprite, bool sliced = false, Color? tint = null)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
            image.color = tint ?? Color.white;
            image.raycastTarget = false;
            return image;
        }

        /// <summary>A gold-rimmed purple panel stretched between two anchors.</summary>
        public static Image Panel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
        {
            return AddImage(Rect(name, parent, anchorMin, anchorMax), Sprite("panel"), sliced: true);
        }

        /// <summary>
        /// Text in the logo font with a dark outline and a soft drop shadow, so it's readable
        /// on any background. It shrinks automatically if it doesn't fit.
        /// </summary>
        public static Text Label(RectTransform rect, string content, int fontSize, Color color, TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            var text = rect.gameObject.AddComponent<Text>();
            text.font = Font;
            text.text = content;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 10;
            text.resizeTextMaxSize = fontSize;

            var outline = rect.gameObject.AddComponent<Outline>();
            outline.effectColor = Ink;
            float thickness = Mathf.Clamp(fontSize / 18f, 2f, 7f);
            outline.effectDistance = new Vector2(thickness, -thickness);

            var shadow = rect.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
            shadow.effectDistance = new Vector2(0f, -thickness * 1.6f);
            return text;
        }

        public static Text Label(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, string content, int fontSize, Color color)
        {
            return Label(Rect(name, parent, anchorMin, anchorMax), content, fontSize, color);
        }

        // ---------------------------------------------------------------- buttons

        /// <summary>
        /// A glossy button with a label. style = "button_green", "button_purple" or "button_gold".
        /// </summary>
        public static Button TextButton(string name, Transform parent, Vector2 anchor, Vector2 size, string label,
            string style, UnityAction onClick, Vector2 offset = default)
        {
            RectTransform rect = Box(name, parent, anchor, size, offset);
            Image image = AddImage(rect, Sprite(style), sliced: true);
            Button button = MakeJuicyButton(image, onClick);

            // The label sits a little high, because the bottom of the button is its 3D "lip".
            RectTransform labelRect = Rect("Label", rect, new Vector2(0.08f, 0.14f), new Vector2(0.92f, 0.95f));
            Label(labelRect, label, Mathf.RoundToInt(size.y * 0.42f), Cream);
            return button;
        }

        /// <summary>A round gold-rimmed button with a white icon. Returns the icon so it can be swapped.</summary>
        public static Button IconButton(string name, Transform parent, Vector2 anchor, float size, string icon,
            UnityAction onClick, out Image iconImage, Vector2 offset = default)
        {
            RectTransform rect = Box(name, parent, anchor, new Vector2(size, size), offset);
            Image image = AddImage(rect, Sprite("round_button"));
            Button button = MakeJuicyButton(image, onClick);

            RectTransform iconRect = Box("Icon", rect, new Vector2(0.5f, 0.5f), new Vector2(size * 0.62f, size * 0.62f));
            iconImage = AddImage(iconRect, Sprite(icon));
            return button;
        }

        static Button MakeJuicyButton(Image image, UnityAction onClick)
        {
            image.raycastTarget = true; // the button's image is what receives taps
            var button = image.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None; // ButtonJuice handles the press animation
            if (onClick != null)
                button.onClick.AddListener(onClick);
            image.gameObject.AddComponent<UiSpring>();
            image.gameObject.AddComponent<ButtonJuice>();
            return button;
        }
    }
}
