// Ouvre un écran quand toutes les bascules (Flip) enfants sont basculées, après un court délai : tous les cartons d'une box vidés.
// À chaque ouverture de l'écran, les bascules sont remises à zéro.
using UnityEngine;

namespace Project.UI
{
    public class NavWhenAllFlipped : MonoBehaviour
    {
        [SerializeField] string screen;
        [SerializeField] float delay = 0.8f;

        float since;
        bool fired;

        void OnEnable()
        {
            since = -1f;
            fired = false;
            foreach (var flip in GetComponentsInChildren<Flip>(true))
            {
                flip.Close();
            }
        }

        void Update()
        {
            var flips = GetComponentsInChildren<Flip>(true);
            foreach (var flip in flips)
            {
                if (!flip.Flipped)
                {
                    since = -1f;
                    return;
                }
            }
            if (fired || flips.Length == 0)
            {
                return;
            }
            since = since < 0f ? Time.time : since;
            if (Time.time - since >= delay)
            {
                fired = true;
                ScreenRouter.Instance.Open(screen);
            }
        }
    }
}
