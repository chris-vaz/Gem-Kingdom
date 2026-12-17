using UnityEngine;
using UnityEngine.UI;

namespace GemKingdom
{
    /// <summary>
    /// The "Only 3 moves left!" banner that swoops in over the board, holds, and slides away.
    ///
    /// Tension is a design tool: the last few moves are when players concentrate hardest, so
    /// the game makes sure they notice. It warns ONCE (when moves hit 3), not on every move,
    /// and the moves counter keeps a gentle heartbeat pulse until the end (see GameUI.Update).
    ///
    /// Animation: slide in from the left with an overshoot (ease-out-back), hold, then slide
    /// out to the right while fading. Unscaled time, so it isn't frozen by a hit-stop.
    /// </summary>
    public class MovesWarning : MonoBehaviour
    {
        const float InTime = 0.3f;
        const float HoldTime = 1.0f;
        const float OutTime = 0.3f;
        const float SlideDistance = 1200f;

        RectTransform rect;
        CanvasGroup group;
        Text label;
        float age = float.MaxValue; // not showing

        public static MovesWarning Create(RectTransform parent)
        {
            RectTransform rect = UiKit.Box("MovesWarning", parent, new Vector2(0.5f, 0.5f), new Vector2(860f, 170f), new Vector2(0f, 120f));
            UiKit.AddImage(rect, UiKit.Sprite("ribbon"), sliced: true);

            var warning = rect.gameObject.AddComponent<MovesWarning>();
            warning.rect = rect;
            warning.group = rect.gameObject.AddComponent<CanvasGroup>();
            warning.group.blocksRaycasts = false; // never block taps on the board
            warning.label = UiKit.Label("Label", rect, new Vector2(0.12f, 0.2f), new Vector2(0.88f, 0.86f), "", 72, UiKit.Cream);
            warning.group.alpha = 0f;
            return warning;
        }

        public void Show(int movesLeft)
        {
            label.text = movesLeft == 1 ? "Last move!" : $"Only {movesLeft} moves left!";
            age = 0f;
        }

        /// <summary>Hide straight away (e.g. the level ended while the banner was up).</summary>
        public void Hide()
        {
            age = float.MaxValue;
            group.alpha = 0f;
        }

        void Update()
        {
            if (age == float.MaxValue)
                return;

            age += Time.unscaledDeltaTime;
            float x;
            float alpha = 1f;

            if (age < InTime)
            {
                x = Mathf.LerpUnclamped(-SlideDistance, 0f, Easing.EaseOutBack(age / InTime));
            }
            else if (age < InTime + HoldTime)
            {
                x = 0f;
            }
            else if (age < InTime + HoldTime + OutTime)
            {
                float t = (age - InTime - HoldTime) / OutTime;
                x = SlideDistance * Easing.EaseInCubic(t);
                alpha = 1f - t;
            }
            else
            {
                Hide();
                return;
            }

            rect.anchoredPosition = new Vector2(x, rect.anchoredPosition.y);
            group.alpha = alpha;
        }
    }
}
