// Écran offre-1 : affiche l'acheteur et le prix de la première offre de la vente désignée (Sales.Select).
using UnityEngine;
using UnityEngine.UI;

namespace Project.Sales.Screens
{
    public class OfferDetail : MonoBehaviour
    {
        [SerializeField] Text[] buyerLabels;
        [SerializeField] Text priceLabel;

        void OnEnable()
        {
            var sale = Sales.Find(Sales.Selected);
            var offer = sale?.offers != null && sale.offers.Length > 0 ? sale.offers[0] : null;
            foreach (var label in buyerLabels)
            {
                label.text = offer != null ? offer.buyer : "";
            }
            priceLabel.text = offer != null ? offer.price.ToString() : "";
        }
    }
}
