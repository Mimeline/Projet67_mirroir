// Une place du garage : nom, rareté et état de la voiture qui l'occupe ; la place disparaît quand elle est vide.
using Project.Save;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Garage
{
    public class GarageSlot : MonoBehaviour
    {
        [SerializeField] Text nameLabel;
        [SerializeField] Text rarityLabel;
        [SerializeField] Text stateLabel;

        public void Show(SaveCar car)
        {
            gameObject.SetActive(true);
            nameLabel.text = GarageLabels.CarName(car.model);
            rarityLabel.text = GarageLabels.Rarity(car.rarity);
            stateLabel.text = GarageLabels.State(car.state);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
