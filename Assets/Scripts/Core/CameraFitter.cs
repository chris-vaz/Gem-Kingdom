using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// Zooms and positions the camera so the whole board always fits on screen,
    /// on any screen shape (wide PC window or tall phone), leaving room for the
    /// UI at the top and bottom. Also draws the gradient background.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFitter : MonoBehaviour
    {
        [SerializeField] BoardManager board;
        [Tooltip("Empty space around the board, in world units.")]
        [SerializeField] float padding = 0.4f;
        [Tooltip("Fraction of the screen height used by the top UI (moves, goals, score).")]
        [SerializeField, Range(0f, 0.4f)] float topReserved = 0.19f;
        [Tooltip("Fraction of the screen height used by the bottom UI (restart button).")]
        [SerializeField, Range(0f, 0.3f)] float bottomReserved = 0.08f;
        [SerializeField] Color backgroundBottom = new Color(0.13f, 0.09f, 0.28f);
        [SerializeField] Color backgroundTop = new Color(0.36f, 0.20f, 0.52f);

        Camera cam;
        SpriteRenderer background;

        void Awake()
        {
            cam = GetComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = backgroundBottom;

            if (board == null)
                board = FindAnyObjectByType<BoardManager>();

            background = new GameObject("Background", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
            background.transform.SetParent(transform, false);
            background.transform.localPosition = new Vector3(0f, 0f, 20f);
            background.sprite = GemSpriteFactory.CreateVerticalGradient(backgroundBottom, backgroundTop);
            background.sortingOrder = -100;
        }

        void LateUpdate()
        {
            if (board == null)
                return;

            Vector2 needed = board.BoardWorldSize + Vector2.one * (padding * 2f);
            float usable = Mathf.Max(0.1f, 1f - topReserved - bottomReserved);

            // Orthographic size = half of the visible height in world units.
            // Pick whichever is bigger: what we need to fit the height, or the width.
            float halfHeight = Mathf.Max(needed.y / (2f * usable), needed.x / (2f * cam.aspect));
            cam.orthographicSize = halfHeight;

            // Shift the camera so the board sits in the middle of the free area.
            float visibleHeight = halfHeight * 2f;
            float areaCentre = bottomReserved + usable / 2f; // 0 = bottom of screen, 1 = top
            Vector3 boardPosition = board.transform.position;
            transform.position = new Vector3(
                boardPosition.x,
                boardPosition.y + (0.5f - areaCentre) * visibleHeight,
                -10f);

            // Stretch the background to cover the whole view.
            Vector2 spriteSize = background.sprite.bounds.size;
            background.transform.localScale = new Vector3(
                visibleHeight * cam.aspect / spriteSize.x * 1.05f,
                visibleHeight / spriteSize.y * 1.05f,
                1f);
        }
    }
}
