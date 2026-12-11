// L'écran de fin : les gains, les items tirés (garder ou vendre) et la voiture (garder ou recycler).
// Les choix vont dans OpeningChoices ; le bouton Terminer (StockNext) les envoie au serveur.
using System.Collections.Generic;
using Project.Boxes.Opening.Data;
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Boxes.Opening.Screens
{
    public class FinScreen : MonoBehaviour
    {
        [SerializeField] Text coins;
        [SerializeField] Text gems;
        [SerializeField] Transform items;
        [SerializeField] GameObject itemTemplate;
        [SerializeField] GameObject carPanel;
        [SerializeField] Choice car;
        [SerializeField] Text carName;
        [SerializeField] Text carState;

        readonly List<GameObject> rows = new List<GameObject>();

        void OnEnable()
        {
            OpeningChoices.Begin(OpeningData.HasCar);
            OpeningChoices.CarChanged += ShowCar;
            car.Changed += PickCar;
            carPanel.SetActive(OpeningData.HasCar);
            if (OpeningData.HasCar)
            {
                carName.text = OpeningCatalog.CarName(OpeningData.Car.model);
                carState.text = OpeningData.Car.state;
            }
            car.Select(0);
            coins.text = $"+{OpeningData.Total(OpeningData.KindCoins)} {OpeningData.KindCoins}";
            gems.text = $"+{OpeningData.Total(OpeningData.KindGems)} {OpeningData.KindGems}";
            Fill();
        }

        void OnDisable()
        {
            OpeningChoices.CarChanged -= ShowCar;
            car.Changed -= PickCar;
        }

        void Fill()
        {
            foreach (var row in rows)
            {
                Destroy(row);
            }
            rows.Clear();
            foreach (var id in OpeningData.ItemIds())
            {
                var copy = Instantiate(itemTemplate, items);
                copy.SetActive(true);
                rows.Add(copy);
                var row = copy.GetComponent<FinItemRow>();
                row.Show(
                    id,
                    OpeningCatalog.ItemName(id),
                    OpeningData.Quantity(id));
            }
        }

        void ShowCar(string choice)
        {
            car.Select(choice == OpeningChoices.Recycle ? 1 : 0);
        }

        void PickCar(int index)
        {
            OpeningChoices.SetCar(index == 1 ? OpeningChoices.Recycle : OpeningChoices.Keep);
        }
    }
}
