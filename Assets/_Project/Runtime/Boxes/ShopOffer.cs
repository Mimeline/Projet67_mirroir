// Une offre de la boutique de box (pack ou ligne d'offre) : toucher l'offre ouvre l'écran d'achat, le confirmer ouvre la box.
// Le nom et le prix sont lus dans les textes de l'offre elle-même.
using Project.Boxes.Opening;
using Project.Boxes.Opening.Screens;
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Boxes
{
    [RequireComponent(typeof(Button))]
    public class ShopOffer : MonoBehaviour
    {
        const string ChoiceScreenName = "box-choix";

        [SerializeField] Text title;
        [SerializeField] Text price;
        [SerializeField] Text detail;

        void Awake()
        {
            GetComponent<Button>().onClick.AddListener(Run);
        }

        void Run()
        {
            var offer = new ItemOffer
            {
                title = title.text,
                detail = detail != null ? detail.text : "",
                price = price.text
            };
            ItemBuy.Open(
                offer,
                Confirm,
                ChoiceScreenName);
        }

        void Confirm()
        {
            OpenSource.Set(OpenSource.Shop);
            ScreenRouter.Instance.Open(BoxScreen.ScreenName);
        }
    }
}
