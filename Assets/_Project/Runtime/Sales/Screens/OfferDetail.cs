// Écran offre-1 : affiche l'acheteur, le prix de départ de la vente et le prix de la première offre de la vente désignée (Sales.Select).
using UnityEngine;
using UnityEngine.UI;

namespace Project.Sales.Screens
{
    public class OfferDetail : MonoBehaviour
    {
        public const string ScreenName = "offre-1";

        [SerializeField] Text[] buyerLabels;
        [SerializeField] Text priceLabel;
        [SerializeField] Text startLabel;
        [SerializeField] Text replyLabel;
        [SerializeField] string replyFormat;

        void OnEnable()
        {
            var sale = Sales.Find(Sales.Selected);
            var offer = sale?.offers != null && sale.offers.Length > 0 ? sale.offers[0] : null;
            foreach (var label in buyerLabels)
            {
                label.text = offer != null ? offer.buyer : "";
            }
            priceLabel.text = offer != null ? offer.price.ToString() : "";
            startLabel.text = sale != null ? Sales.StartPrice(sale.price) : "";
            replyLabel.text = offer != null ? string.Format(replyFormat, offer.price) : "";
        }
    }
}
