// Ligne de la pièce Vente : la vente d'index donné de la sauvegarde, son prix, et son offre (acheteur, prix) s'il y en a une.
// Sans vente, la ligne est cachée ; un clic sur la ligne désigne la vente et ouvre l'écran offres.
using Project.Sales.Screens;
using Project.Save;
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Sales.Rows
{
    public class SaleRowView : MonoBehaviour
    {
        [SerializeField] int index;
        [SerializeField] Text carLabel;
        [SerializeField] Text priceLabel;
        [SerializeField] Text offerLabel;
        [SerializeField] GameObject offerGroup;
        [SerializeField] Text countLabel;

        public SaveSale Sale { get; private set; }

        public SaveOffer Offer { get; private set; }

        void Awake()
        {
            GetComponent<Button>().onClick.AddListener(Open);
        }

        void OnEnable()
        {
            SaveSync.Changed += Show;
            Show(SaveSync.Current);
        }

        void OnDisable()
        {
            SaveSync.Changed -= Show;
        }

        void Open()
        {
            Sales.Select(Sale.car);
            ScreenRouter.Instance.Open(OfferList.ScreenName);
        }

        void Show(SaveState state)
        {
            var all = state?.data?.sales;
            Sale = all != null && index < all.Length ? all[index] : null;
            Offer = Sale?.offers != null && Sale.offers.Length > 0 ? Sale.offers[0] : null;
            GetComponent<Image>().enabled = Sale != null;
            GetComponent<Button>().interactable = Sale != null;
            foreach (Transform child in transform)
            {
                child.gameObject.SetActive(Sale != null);
            }
            if (Sale == null)
            {
                return;
            }
            offerGroup.SetActive(Offer != null);
            countLabel.gameObject.SetActive(Offer != null);
            carLabel.text = SaleNames.Of(Sale.car);
            priceLabel.text = Sales.StartPrice(Sale.price);
            if (Offer == null)
            {
                return;
            }
            countLabel.text = Sale.offers.Length + (Sale.offers.Length > 1 ? " offres" : " offre");
            offerLabel.text = Offer.buyer + " " + Offer.price;
        }
    }
}
