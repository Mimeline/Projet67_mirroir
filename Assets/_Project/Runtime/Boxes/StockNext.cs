// Bouton « Terminer » de l'écran de fin : envoie les choix (POST /boxes/resolve), puis ouvre la box suivante de la réserve, sinon revient à la pièce choisie.
// Si l'envoi échoue, l'écran reste ouvert ; une box déjà résolue (no_opening) compte comme passée.
using Project.Boxes.Opening;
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

        async void Run()
        {
            var button = GetComponent<Button>();
            button.interactable = false;
            var error = await OpeningApi.Resolve();
            button.interactable = true;
            if (error != null && error != OpeningApi.NoOpening)
            {
                return;
            }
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
