// Bascule entre deux objets (le premier est facultatif) : carton fermé ou ouvert, réglage actif ou non.
// Un bouton l'appelle par son événement onClick.
using UnityEngine;

namespace Project.UI
{
    public class Flip : MonoBehaviour
    {
        [SerializeField] GameObject first;
        [SerializeField] GameObject second;

        public void Setup(GameObject firstObject, GameObject secondObject)
        {
            first = firstObject;
            second = secondObject;
        }

        public bool Flipped
        {
            get
            {
                return second != null && second.activeSelf;
            }
        }

        public void Close()
        {
            if (second != null)
            {
                second.SetActive(false);
            }
        }

        public void Toggle()
        {
            Switch(first);
            Switch(second);
        }

        static void Switch(GameObject target)
        {
            if (target != null)
            {
                target.SetActive(!target.activeSelf);
            }
        }
    }
}
