// Écran prix : écrit le prix de chaque palier, puis met en vente la voiture désignée au palier choisi et revient au garage.
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Sales.Screens
{
    public class PriceChoice : MonoBehaviour
    {
        [SerializeField] Choice choice;
        [SerializeField] int[] prices;
        [SerializeField] Text[] labels;
        [SerializeField] Button validate;
        [SerializeField] int garageRoom = 1;

        void Awake()
        {
            for (var index = 0; index < labels.Length && index < prices.Length; index++)
            {
                labels[index].text = prices[index].ToString();
            }
            validate.onClick.AddListener(Run);
        }

        async void Run()
        {
            var car = Sales.Selected;
            if (car == null)
            {
                return;
            }
            if (await Sales.List(car, prices[choice.Selected]))
            {
                ScreenRouter.Instance.Back(garageRoom);
            }
        }
    }
}
