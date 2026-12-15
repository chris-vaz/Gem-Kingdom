using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// One flying piece of a shattered gem: a tiny physics object.
    ///
    /// Each shard has:
    ///   - a velocity        (Linear Velocity: which way and how fast it moves)
    ///   - gravity           (Force/Acceleration: pulls it down over time)
    ///   - drag              (air resistance: slows everything down a little each frame)
    ///   - angular velocity  (how fast it spins, in degrees per second)
    ///
    /// Unity has a ParticleSystem that can do all of this for you, and that's what you'd
    /// normally use. We write it by hand here to learn how it works on the inside.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class GemShard : MonoBehaviour
    {
        const int ShardsPerGem = 7;

        static Transform container;

        SpriteRenderer spriteRenderer;
        Vector3 velocity;
        float angularVelocity;
        float gravity;
        float drag;
        float lifetime;
        float age;
        float startScale;
        Color color;

        /// <summary>Burst a gem into shards that fly outwards from its centre.</summary>
        /// <param name="gemSize">The gem's size in world units, so shards scale with the board.</param>
        public static void SpawnBurst(Vector3 center, Color gemColor, float gemSize)
        {
            // Keep the Hierarchy tidy: every shard goes inside one "Shards" object.
            if (container == null)
                container = new GameObject("Shards").transform;

            for (int i = 0; i < ShardsPerGem; i++)
            {
                // Spread the shards evenly around a circle, plus a little randomness.
                float angle = (i + Random.value * 0.7f) / ShardsPerGem * Mathf.PI * 2f;
                var direction = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);

                var go = new GameObject("Shard", typeof(SpriteRenderer));
                go.transform.SetParent(container, false);
                go.transform.position = center + direction * (gemSize * 0.2f);

                // Quaternion.Euler(x, y, z) builds a rotation from angles in degrees.
                // In 2D we only ever rotate around Z (the axis pointing into the screen).
                go.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

                // Every third shard is almost white, like a sparkle of light.
                bool sparkle = i % 3 == 0;
                Color tint = Color.Lerp(gemColor, Color.white, sparkle ? 0.75f : Random.Range(0f, 0.3f));

                float speed = Random.Range(3f, 6.5f) * gemSize;
                float spin = Random.Range(360f, 900f) * (Random.value < 0.5f ? -1f : 1f);

                go.AddComponent<GemShard>().Launch(
                    velocity: direction * speed + Vector3.up * (2f * gemSize), // a little upward "pop"
                    angularVelocity: spin,
                    gravity: 22f * gemSize,
                    size: gemSize * Random.Range(0.2f, 0.36f),
                    tint: tint);
            }
        }

        void Launch(Vector3 velocity, float angularVelocity, float gravity, float size, Color tint)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = GemSpriteFactory.Shard;
            spriteRenderer.color = tint;
            spriteRenderer.sortingOrder = 4; // in front of the gems

            this.velocity = velocity;
            this.angularVelocity = angularVelocity;
            this.gravity = gravity;
            drag = 2.5f;
            lifetime = Random.Range(0.45f, 0.7f);
            startScale = size;
            color = tint;
            transform.localScale = Vector3.one * size;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            age += dt;
            float t = age / lifetime;
            if (t >= 1f)
            {
                Destroy(gameObject);
                return;
            }

            // 1. Forces change the velocity.
            velocity.y -= gravity * dt;                 // gravity pulls down
            float dragFactor = 1f / (1f + drag * dt);   // air resistance
            velocity *= dragFactor;
            angularVelocity *= dragFactor;

            // 2. Velocity changes the position.
            transform.position += velocity * dt;

            // 3. Angular velocity changes the rotation. Multiplying two quaternions
            //    COMBINES the rotations: "current rotation, then turn a bit more".
            transform.rotation *= Quaternion.Euler(0f, 0f, angularVelocity * dt);

            // Shrink and fade out towards the end of its life.
            transform.localScale = Vector3.one * (startScale * (1f - t * t));
            Color c = color;
            c.a = t < 0.6f ? 1f : 1f - (t - 0.6f) / 0.4f;
            spriteRenderer.color = c;
        }
    }
}
