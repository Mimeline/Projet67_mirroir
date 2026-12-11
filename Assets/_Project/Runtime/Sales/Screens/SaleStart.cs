// Bouton Mettre en vente de la fiche : désigne la voiture de la fiche (à défaut, la première du garage) et ouvre l'écran prix.
using Project.Sales.Rows;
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
            var selected = string.IsNullOrEmpty(car) ? FirstCar() : car;
            Sales.Select(selected);
            SaleNames.Remember(selected);
            ScreenRouter.Instance.Open(PriceChoice.ScreenName);
        }

        static string FirstCar()
        {
            var cars = SaveSync.Current?.data?.cars;
            return cars != null && cars.Length > 0 ? cars[0].id.ToString() : null;
        }
    }
}
