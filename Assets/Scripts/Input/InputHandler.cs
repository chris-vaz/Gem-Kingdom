using UnityEngine;

namespace GemKingdom
{
    /// <summary>
    /// Turns mouse clicks / screen touches into swap requests for the board.
    ///
    /// Two ways to play (both work with mouse AND touch):
    ///   - Tap a gem, then tap a neighbouring gem.
    ///   - Press on a gem and drag it towards a neighbour.
    /// </summary>
    public class InputHandler : MonoBehaviour
    {
        [SerializeField] BoardManager board;
        [Tooltip("How far (in world units / cells) you must drag before it counts as a swap.")]
        [SerializeField] float dragThreshold = 0.4f;

        Camera cam;
        Vector2Int? selectedCell; // the gem currently highlighted (tap-tap mode)
        Vector2Int? pressedCell;  // the gem under the finger while dragging
        Vector3 pressWorldPosition;

        void Awake()
        {
            if (board == null)
                board = GetComponent<BoardManager>();
        }

        void Update()
        {
            if (cam == null)
                cam = Camera.main;
            if (cam == null || board == null)
                return;

            if (!board.CanAcceptInput)
            {
                Deselect();
                pressedCell = null;
                return;
            }

            if (!ReadPointer(out Vector2 screenPosition, out bool pressedThisFrame, out bool isHeld))
                return;

            Vector3 world = cam.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, -cam.transform.position.z));
            world.z = 0f;

            if (pressedThisFrame)
                OnPress(world);
            else if (isHeld && pressedCell.HasValue)
                OnDrag(world);

            if (!isHeld)
                pressedCell = null;
        }

        void OnPress(Vector3 world)
        {
            board.ResetIdleTimer();

            if (!board.TryWorldToCell(world, out Vector2Int cell))
            {
                Deselect(); // clicked outside the board
                return;
            }

            // Second tap on a neighbour of the selected gem -> swap them.
            if (selectedCell.HasValue && IsNeighbour(selectedCell.Value, cell))
            {
                Vector2Int from = selectedCell.Value;
                Deselect();
                board.TrySwap(from, cell);
                return;
            }

            // Otherwise select this gem and start tracking a possible drag.
            Select(cell);
            pressedCell = cell;
            pressWorldPosition = world;
        }

        void OnDrag(Vector3 world)
        {
            Vector3 delta = world - pressWorldPosition;
            if (delta.magnitude < dragThreshold)
                return;

            // Use whichever direction the finger moved most in.
            Vector2Int direction = Mathf.Abs(delta.x) > Mathf.Abs(delta.y)
                ? new Vector2Int((int)Mathf.Sign(delta.x), 0)
                : new Vector2Int(0, (int)Mathf.Sign(delta.y));

            Vector2Int from = pressedCell.Value;
            pressedCell = null;
            Deselect();
            board.TrySwap(from, from + direction);
        }

        void Select(Vector2Int cell)
        {
            Deselect();
            selectedCell = cell;
            board.SetSelected(cell, true);
        }

        void Deselect()
        {
            if (selectedCell.HasValue)
                board.SetSelected(selectedCell.Value, false);
            selectedCell = null;
        }

        static bool IsNeighbour(Vector2Int a, Vector2Int b)
        {
            return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y) == 1;
        }

        /// <summary>
        /// Reads the mouse or the first finger on a touch screen.
        /// Supports both Unity's new Input System and the old Input Manager.
        /// </summary>
        static bool ReadPointer(out Vector2 position, out bool pressedThisFrame, out bool isHeld)
        {
#if ENABLE_INPUT_SYSTEM
            var pointer = UnityEngine.InputSystem.Pointer.current;
            if (pointer == null)
            {
                position = default;
                pressedThisFrame = isHeld = false;
                return false;
            }
            position = pointer.position.ReadValue();
            pressedThisFrame = pointer.press.wasPressedThisFrame;
            isHeld = pointer.press.isPressed;
            return true;
#else
            position = Input.mousePosition;
            pressedThisFrame = Input.GetMouseButtonDown(0);
            isHeld = Input.GetMouseButton(0);
            return true;
#endif
        }
    }
}
