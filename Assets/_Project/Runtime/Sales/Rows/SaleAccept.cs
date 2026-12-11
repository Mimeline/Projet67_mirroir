// Bouton Accepter d'une ligne de vente : accepte l'offre affichée sur la ligne.
using Project.Common.Actions;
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
            if (row.Sale == null || row.Offer == null)
            {
                return;
            }
            await ActionRun.Run(
                SalesCalls.Accept(row.Sale.car, row.Offer.buyer),
                GetComponent<Button>(),
                loading,
                error);
        }
    }
}
