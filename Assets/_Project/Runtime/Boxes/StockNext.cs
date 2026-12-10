// Bouton « Terminer » de l'écran de fin : ouvre la box suivante de la réserve, sinon revient à la pièce choisie.
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Boxes
{
    [RequireComponent(typeof(Button))]
    public class StockNext : MonoBehaviour
    {
        [SerializeField] int room = 2;

        void Awake()
        {
            GetComponent<Button>().onClick.AddListener(Run);
        }

        void Run()
        {
            if (Stock.HasNext)
            {
                ScreenRouter.Instance.Open("box");
                return;
            }
            Stock.End();
            ScreenRouter.Instance.Back(room);
        }
    }
}
