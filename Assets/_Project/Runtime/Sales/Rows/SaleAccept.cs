// Bouton Accepter d'une ligne de vente : accepte l'offre affichée sur la ligne.
using UnityEngine;
using UnityEngine.UI;

namespace Project.Sales.Rows
{
    [RequireComponent(typeof(Button))]
    public class SaleAccept : MonoBehaviour
    {
        [SerializeField] SaleRowView row;

        void Awake()
        {
            GetComponent<Button>().onClick.AddListener(Run);
        }

        async void Run()
        {
            if (row.Sale == null || row.Offer == null)
            {
                return;
            }
            await Sales.Accept(row.Sale.car, row.Offer.buyer);
        }
    }
}
