// Panneau voiture de l'écran prix : écrit le nom de la voiture désignée (Sales.Select).
using UnityEngine;
using UnityEngine.UI;

namespace Project.Sales.Screens
{
    public class PriceCar : MonoBehaviour
    {
        [SerializeField] Text nameLabel;

        void OnEnable()
        {
            nameLabel.text = SaleNames.Of(Sales.Selected);
        }
    }
}
