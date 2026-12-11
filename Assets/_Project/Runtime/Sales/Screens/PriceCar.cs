// Panneau voiture de l'écran prix : écrit le nom de la voiture désignée (Sales.Select).
using Project.Common.Labels;
using Project.Save;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Sales.Screens
{
    public class PriceCar : MonoBehaviour
    {
        [SerializeField] Text nameLabel;
        [SerializeField] Text stateLabel;

        void OnEnable()
        {
            nameLabel.text = SaleNames.Of(Sales.Selected);
            TagLabel.Set(
                stateLabel,
                CarLabels.State(StateOfSelected()));
        }

        static string StateOfSelected()
        {
            var cars = SaveSync.Current?.data?.cars;
            for (var index = 0; cars != null && index < cars.Length; index++)
            {
                if (cars[index].id.ToString() == Sales.Selected)
                {
                    return cars[index].state;
                }
            }
            return null;
        }
    }
}
