// Marque la racine d'un écran de détail et lui donne son nom.
// Le routeur retrouve seul les écrans de la scène, même rangés dans des prefabs.
using UnityEngine;

namespace Project.Lobby
{
    public class ScreenPage : MonoBehaviour
    {
        [SerializeField] string pageName;

        public string PageName
        {
            get { return pageName; }
        }

        public void Setup(string value)
        {
            pageName = value;
        }
    }
}
