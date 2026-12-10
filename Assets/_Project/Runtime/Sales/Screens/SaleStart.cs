// Bouton Mettre en vente de la fiche : désigne la voiture de la fiche et ouvre l'écran prix.
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Sales.Screens
{
    [RequireComponent(typeof(Button))]
    public class SaleStart : MonoBehaviour
    {
        [SerializeField] string car;

        void Awake()
        {
            GetComponent<Button>().onClick.AddListener(Run);
        }

        void Run()
        {
            Sales.Select(car);
            ScreenRouter.Instance.Open("prix");
        }
    }
}
