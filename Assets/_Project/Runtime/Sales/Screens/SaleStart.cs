// Bouton Mettre en vente de la fiche : désigne la voiture de la fiche (à défaut, la première du garage) et ouvre l'écran prix.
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
            Sales.Select(string.IsNullOrEmpty(car) ? FirstCar() : car);
            ScreenRouter.Instance.Open("prix");
        }

        static string FirstCar()
        {
            var cars = SaveSync.Current?.data?.cars;
            return cars != null && cars.Length > 0 ? cars[0].id.ToString() : null;
        }
    }
}
