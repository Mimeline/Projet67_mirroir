// Bascule entre deux objets : carton fermé ou ouvert, réglage actif ou non.
// Un bouton l'appelle par son événement onClick.
using UnityEngine;

namespace Project.Lobby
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

        public void Toggle()
        {
            first.SetActive(!first.activeSelf);
            if (second != null) second.SetActive(!second.activeSelf);
        }
    }
}
