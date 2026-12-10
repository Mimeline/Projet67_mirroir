// Ligne de la pièce Vente : la vente d'index donné de la sauvegarde, son prix, et son offre (acheteur, prix) s'il y en a une.
using Project.Save;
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

        public SaveSale Sale { get; private set; }

        public SaveOffer Offer
        {
            get
            {
                if (Sale == null || Sale.offers == null || Sale.offers.Length == 0)
                {
                    return null;
                }
                return Sale.offers[0];
            }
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

        void Show(SaveState state)
        {
            var all = state?.data?.sales;
            Sale = all != null && index < all.Length ? all[index] : null;
            offerGroup.SetActive(Offer != null);
            carLabel.text = Sale != null ? Sale.car : "";
            priceLabel.text = Sale != null ? Sale.price.ToString() : "";
            offerLabel.text = Offer != null ? Offer.buyer + " " + Offer.price : "";
        }
    }
}
