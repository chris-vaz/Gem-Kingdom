using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// Plays an entrance animation whenever this object is shown (enabled): it fades in and
    /// grows from smaller than normal to full size with a bouncy overshoot.
    ///
    /// OnEnable() runs every time a GameObject is switched on with SetActive(true), which
    /// makes it the perfect place to restart an entrance animation.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class UiPopIn : MonoBehaviour
    {
        [SerializeField] float duration = 0.35f;
        [SerializeField] float delay;
        [SerializeField] float startScale = 0.6f;

        CanvasGroup group;
        float age;

        public void Configure(float duration, float delay, float startScale)
        {
            this.duration = duration;
            this.delay = delay;
            this.startScale = startScale;
        }

        void Awake()
        {
            group = GetComponent<CanvasGroup>();
        }

        void OnEnable()
        {
            age = 0f;
            Apply(0f);
        }

        void Update()
        {
            age += Time.unscaledDeltaTime;
            Apply((age - delay) / duration);
        }

        void Apply(float t)
        {
            t = Mathf.Clamp01(t);
            transform.localScale = Vector3.one * Mathf.LerpUnclamped(startScale, 1f, Easing.EaseOutBack(t));
            group.alpha = Mathf.Clamp01(t * 2.5f); // fades in quickly, during the first part of the pop
        }
    }
}
