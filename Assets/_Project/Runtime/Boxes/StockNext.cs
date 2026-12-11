// Bouton « Terminer » de l'écran de fin : envoie les choix (POST /boxes/resolve), puis ouvre la box suivante de la réserve, sinon revient à la pièce choisie.
// Si l'envoi échoue, l'écran reste ouvert et l'erreur s'affiche ; sans ouverture à résoudre (no_opening), la sauvegarde est relue puis on quitte vers la pièce sans rouvrir de box.
using Project.Boxes.Opening;
using Project.Boxes.Opening.Screens;
using Project.Save;
using Project.UI;
using Project.UI.Loading;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Boxes
{
    [RequireComponent(typeof(Button))]
    public class StockNext : MonoBehaviour
    {
        [SerializeField] int room = 2;
        [SerializeField] Spinner loading;
        [SerializeField] GameObject error;

        void Awake()
        {
            GetComponent<Button>().onClick.AddListener(Run);
        }

        async void Run()
        {
            var button = GetComponent<Button>();
            button.interactable = false;
            error.SetActive(false);
            loading.Show();
            var code = await OpeningApi.Resolve();
            loading.Hide();
            button.interactable = true;
            if (code == OpeningApi.NoOpening)
            {
                await SaveSync.Refresh();
                Stock.End();
                ScreenRouter.Instance.Back(room);
                return;
            }
            if (code != null)
            {
                error.SetActive(true);
                return;
            }
            if (Stock.HasNext)
            {
                ScreenRouter.Instance.Open(BoxScreen.ScreenName);
                return;
            }
            Stock.End();
            ScreenRouter.Instance.Back(room);
        }
    }
}
