using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// The VISUAL side of a single gem on the board.
    ///
    /// Important idea: a Gem does NOT decide anything about the game (matching, scoring...).
    /// The BoardManager owns the grid and tells gems where to move. A Gem only knows how to
    /// animate itself: move, look selected, wobble as a hint, and pop when cleared.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class Gem : MonoBehaviour
    {
        const float PopDuration = 0.25f;
        const float LandDuration = 0.12f;

        public GemType Type { get; private set; }
        public Vector2Int GridPosition { get; set; }
        public bool IsMoving => isMoving;

        SpriteRenderer spriteRenderer;
        float baseScale = 1f;

        // movement animation
        bool isMoving;
        bool accelerate;
        Vector3 moveFrom;
        Vector3 moveTo;
        float moveTime;
        float moveDuration;

        // other animation states
        bool isSelected;
        bool isHinting;
        bool isPopping;
        float popTime;
        float landTime = LandDuration; // >= LandDuration means "not landing"

        public void Init(GemType type, Vector2Int gridPosition, float scale)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = GemSpriteFactory.GetGemSprite(type);
            Type = type;
            GridPosition = gridPosition;
            baseScale = scale;
            transform.localScale = Vector3.one * baseScale;
            name = $"Gem {type} ({gridPosition.x},{gridPosition.y})";
        }

        /// <summary>
        /// Animate to a world position.
        /// accelerate = true makes it speed up like it's falling under gravity.
        /// </summary>
        public void MoveTo(Vector3 target, float duration, bool accelerate)
        {
            moveFrom = transform.position;
            moveTo = target;
            moveTime = 0f;
            moveDuration = Mathf.Max(0.01f, duration);
            this.accelerate = accelerate;
            isMoving = true;
        }

        public void SetSelected(bool selected)
        {
            isSelected = selected;
            spriteRenderer.sortingOrder = selected ? 2 : 0;
        }

        public void SetHint(bool hint)
        {
            isHinting = hint;
        }

        /// <summary>Play the "cleared" animation, then destroy this GameObject.</summary>
        public void Pop()
        {
            isPopping = true;
            isSelected = false;
            isHinting = false;
            popTime = 0f;
            spriteRenderer.sortingOrder = 3;
        }

        void Update()
        {
            if (isPopping)
            {
                UpdatePop();
                return;
            }

            UpdateMovement();
            UpdateScale();
        }

        void UpdateMovement()
        {
            if (!isMoving)
                return;

            moveTime += Time.deltaTime;
            float t = Mathf.Clamp01(moveTime / moveDuration);

            // Easing: t*t speeds up (falling). The smoothstep formula eases in and out (swapping).
            float eased = accelerate ? t * t : t * t * (3f - 2f * t);
            transform.position = Vector3.LerpUnclamped(moveFrom, moveTo, eased);

            if (t >= 1f)
            {
                transform.position = moveTo;
                isMoving = false;
                if (accelerate)
                    landTime = 0f; // little squash when a falling gem lands
            }
        }

        void UpdateScale()
        {
            Vector3 scale = Vector3.one;

            if (isSelected)
                scale *= 1.12f + Mathf.Sin(Time.time * 8f) * 0.03f;
            else if (isHinting)
                scale *= 1f + Mathf.Abs(Mathf.Sin(Time.time * 6f)) * 0.12f;

            if (landTime < LandDuration)
            {
                landTime += Time.deltaTime;
                float squash = Mathf.Sin(Mathf.Clamp01(landTime / LandDuration) * Mathf.PI) * 0.12f;
                scale.x *= 1f + squash;
                scale.y *= 1f - squash;
            }

            transform.localScale = scale * baseScale;
        }

        void UpdatePop()
        {
            popTime += Time.deltaTime;
            float t = Mathf.Clamp01(popTime / PopDuration);

            // Grow a little, then shrink to nothing while fading out.
            float scale = t < 0.3f
                ? Mathf.Lerp(1f, 1.3f, t / 0.3f)
                : Mathf.Lerp(1.3f, 0f, (t - 0.3f) / 0.7f);
            transform.localScale = Vector3.one * (scale * baseScale);

            Color c = spriteRenderer.color;
            c.a = 1f - t * t;
            spriteRenderer.color = c;

            if (t >= 1f)
                Destroy(gameObject);
        }
    }
}
