// L'écran d'achat intermédiaire : l'offre touchée en grand, son prix sur l'unique bouton ; toucher ce bouton confirme, le retour annule.
// Réutilisable : le contexte fournit l'offre, l'écran de retour et ce qu'il fait de la confirmation.
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public class ItemBuy : MonoBehaviour
    {
        public const string ScreenName = "item-buy";

        [SerializeField] Image photo;
        [SerializeField] Text title;
        [SerializeField] Text detail;
        [SerializeField] Button buy;
        [SerializeField] Button back;

        public static void Open(
            ItemOffer offer,
            Action confirmed,
            string backScreen)
        {
            var screen = FindFirstObjectByType<ItemBuy>(FindObjectsInactive.Include);
            ScreenRouter.Instance.Open(ScreenName);
            screen.Show(
                offer,
                confirmed,
                backScreen);
            DialogRules.Set(DialogRules.Remote);
        }

        void Show(
            ItemOffer offer,
            Action confirmed,
            string backScreen)
        {
            photo.sprite = offer.image;
            title.text = offer.title;
            detail.text = offer.detail;
            buy.GetComponentInChildren<Text>().text = offer.price;
            buy.onClick.RemoveAllListeners();
            buy.onClick.AddListener(() => confirmed());
            back.onClick.RemoveAllListeners();
            back.onClick.AddListener(() => ScreenRouter.Instance.Open(backScreen));
        }
    }
}
