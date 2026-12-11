// Bouton Mettre en vente de la fiche : désigne la voiture de la fiche (celle désignée au garage, à défaut la première) et ouvre l'écran prix.
using Project.Save;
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
            var selected = string.IsNullOrEmpty(car) ? Pick() : car;
            Sales.Select(selected);
            SaleNames.Remember(selected);
            ScreenRouter.Instance.Open(PriceChoice.ScreenName);
        }

        static string Pick()
        {
            var cars = SaveSync.Current?.data?.cars;
            for (var index = 0; cars != null && index < cars.Length; index++)
            {
                if (cars[index].id.ToString() == Sales.Selected)
                {
                    return Sales.Selected;
                }
            }
            return cars != null && cars.Length > 0 ? cars[0].id.ToString() : null;
        }
    }
}
