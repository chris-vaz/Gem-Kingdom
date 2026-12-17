using UnityEngine;
using UnityEngine.UI;

namespace GemKingdom
{
    /// <summary>
    /// "+120" floating up from where a match happened, then fading away.
    ///
    /// Why bother? The score counter at the top tells you your total; this tells you what THIS
    /// move was worth, right where your eyes already are. Chain reactions show bigger, brighter
    /// numbers, so the player learns "cascades are worth more" without reading any rules.
    ///
    /// A CanvasGroup fades the text, its outline and its shadow together with one number.
    /// Uses unscaled time so it keeps moving during a hit-stop.
    /// </summary>
    public class FloatingScore : MonoBehaviour
    {
        const float PopTime = 0.18f;
        const float Lifetime = 0.95f;
        const float FadeTime = 0.3f;
        const float Rise = 130f;

        static readonly Color[] CascadeColors =
        {
            new Color32(0xFF, 0xF4, 0xD6, 0xFF), // 1st step: cream
            new Color32(0xFF, 0xD3, 0x4A, 0xFF), // 2nd: gold
            new Color32(0x7F, 0xE8, 0xFF, 0xFF), // 3rd: sky blue
            new Color32(0xFF, 0x8C, 0xE0, 0xFF), // 4th and up: pink
        };

        RectTransform rect;
        CanvasGroup group;
        Vector2 start;
        float age;

        public static void Show(RectTransform space, Vector2 position, int points, int cascade)
        {
            int step = Mathf.Clamp(cascade - 1, 0, CascadeColors.Length - 1);
            RectTransform rect = UiKit.Box("FloatingScore", space, new Vector2(0.5f, 0.5f), new Vector2(420f, 130f));
            rect.anchoredPosition = position;

            Text text = UiKit.Label(rect, $"+{points}", 64 + 10 * step, CascadeColors[step]);
            text.horizontalOverflow = HorizontalWrapMode.Overflow;

            var score = rect.gameObject.AddComponent<FloatingScore>();
            score.rect = rect;
            score.group = rect.gameObject.AddComponent<CanvasGroup>();
            score.group.blocksRaycasts = false;
            score.start = position;
            rect.localScale = Vector3.zero;
        }

        void Update()
        {
            age += Time.unscaledDeltaTime;
            if (age >= Lifetime)
            {
                Destroy(gameObject);
                return;
            }

            // Pop in with an overshoot, drift up while slowing down (ease-out), fade at the end.
            float scale = age < PopTime ? Easing.EaseOutBack(age / PopTime) : 1f;
            rect.localScale = Vector3.one * scale;
            rect.anchoredPosition = start + new Vector2(0f, Rise * Easing.EaseOutCubic(age / Lifetime));
            group.alpha = Mathf.Clamp01((Lifetime - age) / FadeTime);
        }
    }
}
