// Verrou d'entrée : tant qu'une cible est posée, seuls les appuis sur elle comptent, toutes les autres entrées sont ignorées.
// Il se lève quand la cible est touchée ou à l'appel de Release ; il se pose sur le canvas de la cible.
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project.UI
{
    public class InputFocus : MonoBehaviour, ICanvasRaycastFilter
    {
        static RectTransform target;
        static bool pressed;

        public static bool Locked
        {
            get
            {
                return target != null;
            }
        }

        public static bool Pressing
        {
            get
            {
                return pressed && target != null;
            }
        }

        public static bool Pressed
        {
            get
            {
                return pressed;
            }
        }

        public static bool Blocking
        {
            get
            {
                return target != null && target.gameObject.activeInHierarchy;
            }
        }

        public static void Lock(RectTransform value)
        {
            target = value;
            pressed = false;
            var root = value.GetComponentInParent<Canvas>().rootCanvas.gameObject;
            if (root.GetComponent<InputFocus>() == null)
            {
                root.AddComponent<InputFocus>();
            }
        }

        public static void Release()
        {
            target = null;
        }

        public bool IsRaycastLocationValid(Vector2 point, Camera camera)
        {
            return !Blocking || RectTransformUtility.RectangleContainsScreenPoint(target, point, camera);
        }

        void LateUpdate()
        {
            var pointer = Pointer.current;
            if (!Blocking || pointer == null)
            {
                return;
            }
            if (pointer.press.wasPressedThisFrame)
            {
                pressed = Touching(pointer);
            }
            if (pointer.press.wasReleasedThisFrame && pressed && Touching(pointer))
            {
                Release();
            }
        }

        static bool Touching(Pointer pointer)
        {
            return RectTransformUtility.RectangleContainsScreenPoint(target, pointer.position.ReadValue(), null);
        }
    }
}
