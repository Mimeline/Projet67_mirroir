// Verrou d'entrée : tant qu'une cible est posée, seuls les appuis sur elle comptent, toutes les autres entrées sont ignorées.
// Il se lève quand la cible est touchée ou à l'appel de Release ; il se pose sur le canvas de la cible.
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project.UI
{
    public class InputFocus : MonoBehaviour, ICanvasRaycastFilter
    {
        public static void Lock(RectTransform value)
        {
            FocusState.target = value;
            FocusState.pressed = false;
            var root = value.GetComponentInParent<Canvas>().rootCanvas.gameObject;
            if (root.GetComponent<InputFocus>() == null)
            {
                root.AddComponent<InputFocus>();
            }
        }

        public static void Release()
        {
            FocusState.target = null;
        }

        public bool IsRaycastLocationValid(Vector2 point, Camera camera)
        {
            return !FocusState.Blocking || RectTransformUtility.RectangleContainsScreenPoint(
                FocusState.target,
                point,
                camera);
        }

        void LateUpdate()
        {
            var pointer = Pointer.current;
            if (!FocusState.Blocking || pointer == null)
            {
                return;
            }
            if (pointer.press.wasPressedThisFrame)
            {
                FocusState.pressed = Touching(pointer) && !FocusState.Inert;
            }
            if (pointer.press.wasReleasedThisFrame && FocusState.pressed && Touching(pointer))
            {
                Release();
            }
        }

        static bool Touching(Pointer pointer)
        {
            return RectTransformUtility.RectangleContainsScreenPoint(
                FocusState.target,
                pointer.position.ReadValue(),
                null);
        }
    }
}
