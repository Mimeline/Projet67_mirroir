// Une place du garage : nom, rareté et état de la voiture qui l'occupe ; la place disparaît quand elle est vide.
using Project.Common.Labels;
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

        SaveCar shown;

        void Awake()
        {
            var button = GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(SelectForSale);
            }
        }

        void SelectForSale()
        {
            if (shown != null)
            {
                Sales.Sales.Select(shown.id.ToString());
            }
        }

        public void Show(SaveCar car)
        {
            shown = car;
            gameObject.SetActive(true);
            nameLabel.text = GarageLabels.CarName(car.model);
            TagLabel.Set(rarityLabel, CarLabels.Rarity(car.rarity));
            TagLabel.Set(stateLabel, CarLabels.State(car.state));
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
