// Un carton de la rangée : son contenu est écrit sur sa face cachée, visible au retournement (bascule Flip).
// Le carton est une copie du modèle : il se remet fermé à sa création.
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Boxes.Opening.Screens
{
    public class CartonView : MonoBehaviour
    {
        [SerializeField] Text content;

        public void Show(string text)
        {
            content.text = text;
            var flip = GetComponentInChildren<Flip>(true);
            if (flip != null)
            {
                flip.Close();
            }
        }
    }
}
