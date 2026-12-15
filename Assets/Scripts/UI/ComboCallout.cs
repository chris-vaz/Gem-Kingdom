using UnityEngine;
using UnityEngine.UI;

namespace GemKingdom
{
    /// <summary>
    /// The big "Good!", "Great!", "Amazing!", "Spectacular!" words that pop up on combos.
    ///
    /// The animation has three parts:
    ///   1. Pop in:  scale from 0 to full size with an OVERSHOOT (goes a bit too big, then
    ///               settles back). This "ease out back" curve is what makes UI feel bouncy.
    ///   2. Hold:    stay still so the player can read it.
    ///   3. Fly out: drift upwards while fading away.
    /// </summary>
    public class ComboCallout : MonoBehaviour
    {
        const float PopInTime = 0.25f;
        const float HoldTime = 0.45f;
        const float FadeTime = 0.4f;
        const float RiseDistance = 80f;

        static readonly string[] Words = { "", "Good!", "Great!", "Amazing!", "Spectacular!" };
        static readonly Color[] WordColors =
        {
            Color.white,
            new Color(0.55f, 1f, 0.55f),   // Good: green
            new Color(0.45f, 0.85f, 1f),   // Great: sky blue
            new Color(1f, 0.84f, 0.3f),    // Amazing: gold
            new Color(1f, 0.5f, 0.85f),    // Spectacular: pink
        };

        Text text;
        Outline outline;
        RectTransform rect;
        Vector2 restPosition;
        float age = float.MaxValue; // "not showing anything"
        float tilt;
        Color wordColor;

        /// <summary>Creates the callout as a child of a UI canvas.</summary>
        public static ComboCallout Create(Transform parent, Font font)
        {
            var go = new GameObject("ComboCallout", typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.55f);
            rect.sizeDelta = new Vector2(1000f, 240f);

            var text = go.AddComponent<Text>();
            text.font = font;
            text.fontSize = 150;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.raycastTarget = false; // don't block taps on the board

            // A thick dark outline plus a drop shadow make the text readable over anything.
            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0.16f, 0.05f, 0.29f);
            outline.effectDistance = new Vector2(6f, -6f);
            go.AddComponent<Shadow>().effectDistance = new Vector2(0f, -12f);

            var callout = go.AddComponent<ComboCallout>();
            callout.text = text;
            callout.outline = outline;
            callout.rect = rect;
            callout.restPosition = rect.anchoredPosition;
            callout.SetAlpha(0f);
            return callout;
        }

        /// <summary>Show the word for this combo level (1 = "Good!" ... 4+ = "Spectacular!").</summary>
        public void Show(int comboLevel)
        {
            if (comboLevel <= 0)
                return;

            int index = Mathf.Min(comboLevel, Words.Length - 1);
            text.text = Words[index];
            wordColor = WordColors[index];
            tilt = Random.Range(-6f, 6f); // a slight random tilt looks more lively
            age = 0f;
        }

        void Update()
        {
            age += Time.deltaTime;
            float total = PopInTime + HoldTime + FadeTime;
            if (age >= total)
            {
                SetAlpha(0f);
                return;
            }

            float scale;
            float rise = 0f;
            float alpha = 1f;

            if (age < PopInTime)
            {
                scale = EaseOutBack(age / PopInTime);
            }
            else if (age < PopInTime + HoldTime)
            {
                scale = 1f;
            }
            else
            {
                float t = (age - PopInTime - HoldTime) / FadeTime;
                scale = 1f + t * 0.15f;
                rise = t * t * RiseDistance;
                alpha = 1f - t;
            }

            rect.localScale = Vector3.one * scale;
            rect.localRotation = Quaternion.Euler(0f, 0f, tilt);
            rect.anchoredPosition = restPosition + new Vector2(0f, rise);
            SetAlpha(alpha);
        }

        /// <summary>
        /// Goes from 0 to 1 but overshoots to about 1.1 first. A standard formula from the
        /// "easing functions" family (easings.net has graphs of all of them).
        /// </summary>
        static float EaseOutBack(float t)
        {
            const float c1 = 1.70158f; // how far it overshoots
            const float c3 = c1 + 1f;
            float u = t - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }

        void SetAlpha(float alpha)
        {
            Color c = wordColor;
            c.a = alpha;
            text.color = c;

            Color o = outline.effectColor;
            o.a = alpha;
            outline.effectColor = o;
        }
    }
}
