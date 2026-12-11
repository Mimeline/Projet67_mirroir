// Roue de chargement : tourne tant que son objet est actif. Show() l'affiche, Hide() la cache.
using UnityEngine;

namespace Project.UI.Loading
{
    public class Spinner : MonoBehaviour
    {
        [SerializeField] float degreesPerSecond = 360f;

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        void Update()
        {
            transform.Rotate(
                0f,
                0f,
                -degreesPerSecond * Time.unscaledDeltaTime);
        }
    }
}
