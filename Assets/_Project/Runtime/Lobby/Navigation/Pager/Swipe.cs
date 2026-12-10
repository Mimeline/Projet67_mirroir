// Lit un glissement horizontal du doigt ou de la souris.
// Rend -1 (pièce précédente), 1 (suivante) ou 0.
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project.Lobby
{
    public class Swipe
    {
        const float Threshold = 70f;

        Vector2 start;
        bool down;

        public int Poll()
        {
            var pointer = Pointer.current;
            if (pointer == null) return 0;
            if (pointer.press.wasPressedThisFrame) Begin(pointer);
            if (!pointer.press.wasReleasedThisFrame) return 0;
            if (!down) return 0;
            down = false;
            return Direction(pointer.position.ReadValue() - start);
        }

        void Begin(Pointer pointer)
        {
            start = pointer.position.ReadValue();
            down = true;
        }

        static int Direction(Vector2 delta)
        {
            if (Mathf.Abs(delta.x) < Threshold) return 0;
            if (Mathf.Abs(delta.x) < Mathf.Abs(delta.y)) return 0;
            return delta.x < 0f ? 1 : -1;
        }
    }
}
