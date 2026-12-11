// Écran offres : la voiture de la vente désignée (Sales.Select), son prix de départ, et une ligne par offre reçue.
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Sales.Screens
{
    public class OfferList : MonoBehaviour
    {
        public const string ScreenName = "offres";

        [Serializable]
        class OfferSlot
        {
            public GameObject root;
            public Text buyer;
            public Text price;
        }

        [SerializeField] Text carLabel;
        [SerializeField] Text startLabel;
        [SerializeField] OfferSlot[] slots;

        void OnEnable()
        {
            var sale = Sales.Find(Sales.Selected);
            carLabel.text = Rows.SaleNames.Of(Sales.Selected);
            startLabel.text = sale != null ? Sales.StartPrice(sale.price) : "";
            for (var index = 0; index < slots.Length; index++)
            {
                var found = sale?.offers != null && index < sale.offers.Length;
                slots[index].root.SetActive(found);
                if (found)
                {
                    slots[index].buyer.text = sale.offers[index].buyer;
                    slots[index].price.text = sale.offers[index].price + " coins";
                }
            }
        }
    }
}
