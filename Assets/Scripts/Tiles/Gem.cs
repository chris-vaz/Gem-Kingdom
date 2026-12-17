using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// The VISUAL side of a single gem on the board.
    ///
    /// Important idea: a Gem does NOT decide anything about the game (matching, scoring...).
    /// The BoardManager owns the grid and tells gems where to go. A Gem only knows how to
    /// animate itself: slide (swap), fall with gravity and bounce, look selected, wobble as
    /// a hint, and shatter when cleared.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class Gem : MonoBehaviour
    {
        const float PopDuration = 0.18f;
        const float LandDuration = 0.14f;

        public GemType Type { get; private set; }
        public Vector2Int GridPosition { get; set; }
        public bool IsMoving => isSliding || isFalling;

        SpriteRenderer spriteRenderer;
        float baseScale = 1f;

        // Sliding (used for swaps): a fixed-time animation with smoothstep easing.
        bool isSliding;
        Vector3 slideFrom;
        Vector3 slideTo;
        float slideTime;
        float slideDuration;

        // Falling (used for gravity): a tiny physics simulation.
        bool isFalling;
        Vector3 fallTarget;
        float fallSpeed;        // current speed, in world units per second. Positive = downwards.
        float gravity;          // acceleration, in world units per second squared
        float bounciness;       // "coefficient of restitution": 0 = no bounce, 1 = bounces forever
        float maxBounceSpeed;   // caps the bounce so gems never hop into the gem above

        // Other animation states
        bool isSelected;
        bool isHinting;
        bool isPopping;
        float popTime;
        float landTime = LandDuration; // >= LandDuration means "not landing"
        float landSquash;              // how strongly the last landing squashed the gem

        public void Init(GemType type, Vector2Int gridPosition, float scale)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = GemSpriteFactory.GetGemSprite(type);
            // Only draw inside the board's SpriteMask, so new gems slide in from the top edge.
            spriteRenderer.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            Type = type;
            GridPosition = gridPosition;
            baseScale = scale;
            transform.localScale = Vector3.one * baseScale;
            name = $"Gem {type} ({gridPosition.x},{gridPosition.y})";
        }

        /// <summary>Slide smoothly to a position in a fixed time. Used for swaps.</summary>
        public void SlideTo(Vector3 target, float duration)
        {
            isFalling = false;
            slideFrom = transform.position;
            slideTo = target;
            slideTime = 0f;
            slideDuration = Mathf.Max(0.01f, duration);
            isSliding = true;
        }

        /// <summary>
        /// Fall straight down to a position under gravity, then bounce a little.
        /// </summary>
        /// <param name="gravity">Acceleration in world units per second squared.</param>
        /// <param name="bounciness">How much speed survives a bounce (0..1).</param>
        /// <param name="maxBounceHeight">The highest a gem may bounce, in world units.</param>
        public void FallTo(Vector3 target, float gravity, float bounciness, float maxBounceHeight)
        {
            isSliding = false;
            if (!isFalling)
                fallSpeed = 0f; // start from rest (a gem already falling keeps its speed)

            fallTarget = target;
            this.gravity = gravity;
            this.bounciness = bounciness;

            // Physics: something thrown upwards at speed v rises to a height of v² / (2g).
            // Turn that around to get the speed that reaches exactly maxBounceHeight: v = √(2gh).
            maxBounceSpeed = Mathf.Sqrt(2f * gravity * maxBounceHeight);
            isFalling = true;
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

        /// <summary>
        /// Remove this gem. With shatter = true it bursts into spinning shards (a match);
        /// otherwise it just shrinks away (used when the board is shuffled).
        /// </summary>
        public void Pop(bool shatter = true)
        {
            isPopping = true;
            isSelected = false;
            isHinting = false;
            popTime = 0f;
            spriteRenderer.sortingOrder = 3;

            if (shatter)
                GemShard.SpawnBurst(transform.position, GemTypes.GetColor(Type), baseScale);
        }

        void Update()
        {
            if (isPopping)
            {
                UpdatePop();
                return;
            }

            UpdateSlide();
            UpdateFall();
            UpdateScale();
        }

        void UpdateSlide()
        {
            if (!isSliding)
                return;

            slideTime += Time.deltaTime;
            float t = Mathf.Clamp01(slideTime / slideDuration);

            // Smoothstep easing: starts slow, speeds up, ends slow. (It's a cubic Hermite curve.)
            float eased = t * t * (3f - 2f * t);
            transform.position = Vector3.LerpUnclamped(slideFrom, slideTo, eased);

            if (t >= 1f)
            {
                transform.position = slideTo;
                isSliding = false;
            }
        }

        /// <summary>
        /// One physics step per frame (this is called "Euler integration"):
        ///   1. gravity changes the speed:      speed    += gravity * time
        ///   2. the speed changes the position: position += speed   * time
        /// Do that every frame and you get a real accelerating fall.
        /// </summary>
        void UpdateFall()
        {
            if (!isFalling)
                return;

            float dt = Time.deltaTime;
            fallSpeed += gravity * dt;

            Vector3 position = transform.position;
            position.x = fallTarget.x;
            position.y -= fallSpeed * dt;

            // Did we reach (or pass) the target cell this frame?
            if (position.y <= fallTarget.y && fallSpeed > 0f)
            {
                position.y = fallTarget.y;
                float impactSpeed = fallSpeed;

                // Squash on impact: the faster the hit, the bigger the squash.
                landSquash = Mathf.Clamp01(impactSpeed / (gravity * 0.25f)) * 0.16f;
                landTime = 0f;

                // Bounce: flip the speed upwards and keep only a fraction of it (restitution).
                float bounceSpeed = Mathf.Min(impactSpeed * bounciness, maxBounceSpeed);

                // Tiny bounces would just look like jitter, so below a threshold we stop.
                // (gravity * 0.03 = the speed gained in 0.03 seconds of falling.)
                if (bounceSpeed > gravity * 0.03f)
                {
                    fallSpeed = -bounceSpeed;
                }
                else
                {
                    fallSpeed = 0f;
                    isFalling = false;
                }
            }

            transform.position = position;
        }

        void UpdateScale()
        {
            Vector3 scale = Vector3.one;

            if (isSelected)
                scale *= 1.12f + Mathf.Sin(Time.time * 8f) * 0.03f;
            else if (isHinting)
                scale *= 1f + Mathf.Abs(Mathf.Sin(Time.time * 6f)) * 0.12f;

            // Stretch: fast-falling gems get a little taller and thinner (classic cartoon trick).
            if (isFalling && fallSpeed > 0f)
            {
                float stretch = Mathf.Clamp01(fallSpeed / (gravity * 0.4f)) * 0.1f;
                scale.x *= 1f - stretch * 0.5f;
                scale.y *= 1f + stretch;
            }

            // Squash: just after landing, the gem gets wider and flatter for a moment.
            if (landTime < LandDuration)
            {
                landTime += Time.deltaTime;
                float squash = Mathf.Sin(Mathf.Clamp01(landTime / LandDuration) * Mathf.PI) * landSquash;
                scale.x *= 1f + squash;
                scale.y *= 1f - squash;
            }

            transform.localScale = scale * baseScale;
        }

        void UpdatePop()
        {
            popTime += Time.deltaTime;
            float t = Mathf.Clamp01(popTime / PopDuration);

            // Swell up for a split second, then vanish (the shards take over from here).
            float scale = t < 0.4f
                ? Mathf.Lerp(1f, 1.25f, t / 0.4f)
                : Mathf.Lerp(1.25f, 0f, (t - 0.4f) / 0.6f);
            transform.localScale = Vector3.one * (scale * baseScale);

            Color c = spriteRenderer.color;
            c.a = 1f - t * t;
            spriteRenderer.color = c;

            if (t >= 1f)
                Destroy(gameObject);
        }
    }
}
