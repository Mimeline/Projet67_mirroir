// État du verrou d'entrée : la cible posée et l'appui commencé sur elle.
// Inert : la cible est un bouton grisé, que le toucher ne lève pas.
// Lu par InputFocus, la main du dialogue et le défilement des pièces.
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public static class FocusState
    {
        internal static RectTransform target;
        internal static bool pressed;

        public static bool Locked
        {
            get { return target != null; }
        }

        public static bool Pressing
        {
            get { return pressed && target != null; }
        }

        public static bool Pressed
        {
            get { return pressed; }
        }

        public static bool Inert
        {
            get
            {
                var selectable = target == null ? null : target.GetComponent<Selectable>();
                return selectable != null && !selectable.IsInteractable();
            }
        }

        public static bool Blocking
        {
            get { return target != null && target.gameObject.activeInHierarchy; }
        }
    }
}
