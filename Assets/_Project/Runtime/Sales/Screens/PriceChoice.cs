// Écran prix : écrit le prix de chaque palier, puis met en vente la voiture désignée au palier choisi et revient au garage.
using Project.Events.Steps;
using Project.UI;
using Project.UI.Loading;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Sales.Screens
{
    public class PriceChoice : MonoBehaviour
    {
        public const string ScreenName = "prix";

        [SerializeField] Choice choice;
        [SerializeField] int[] prices;
        [SerializeField] Text[] labels;
        [SerializeField] Button validate;
        [SerializeField] Spinner loading;
        [SerializeField] GameObject error;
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
            var failure = await ActionRun.Run(
                EventGate.Watch(SalesCalls.List(
                    car,
                    prices[choice.Selected])),
                validate,
                loading,
                error);
            if (failure == null)
            {
                EventCursor.AdvanceAt(ScreenName);
                ScreenRouter.Instance.Back(garageRoom);
            }
        }
    }
}
