// Bouton Accepter : accepte la première offre de la ligne de vente où il se trouve, ou de la vente désignée (Sales.Select) sans ligne.
using Project.Events.Steps;
using Project.Save;
using Project.UI.Loading;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Sales.Rows
{
    [RequireComponent(typeof(Button))]
    public class SaleAccept : MonoBehaviour
    {
        [SerializeField] SaleRowView row;
        [SerializeField] Spinner loading;
        [SerializeField] GameObject error;

        void Awake()
        {
            GetComponent<Button>().onClick.AddListener(Run);
        }

        async void Run()
        {
            var sale = row != null ? row.Sale : Sales.Find(Sales.Selected);
            var offer = row != null ? row.Offer : FirstOffer(sale);
            if (sale == null || offer == null)
            {
                return;
            }
            var failure = await ActionRun.Run(
                EventGate.Watch(SalesCalls.Accept(
                    sale.car,
                    offer.buyer)),
                GetComponent<Button>(),
                loading,
                error);
            if (failure == null)
            {
                Lock();
            }
        }

        void Lock()
        {
            foreach (var button in transform.parent.GetComponentsInChildren<Button>())
            {
                button.interactable = false;
            }
        }

        static SaveOffer FirstOffer(SaveSale sale)
        {
            return sale?.offers != null && sale.offers.Length > 0 ? sale.offers[0] : null;
        }
    }
}
