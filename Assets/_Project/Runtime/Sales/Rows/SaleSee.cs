// Bouton Voir d'une ligne de vente : désigne la vente et ouvre l'écran offre-1 sur son offre.
using Project.Sales.Screens;
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Sales.Rows
{
    [RequireComponent(typeof(Button))]
    public class SaleSee : MonoBehaviour
    {
        [SerializeField] SaleRowView row;

        void Awake()
        {
            GetComponent<Button>().onClick.AddListener(Run);
        }

        void Run()
        {
            if (row.Sale == null || row.Offer == null)
            {
                return;
            }
            Sales.Select(row.Sale.car);
            ScreenRouter.Instance.Open(OfferDetail.ScreenName);
        }
    }
}
