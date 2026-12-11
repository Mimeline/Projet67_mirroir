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
        public const string ScreenName = "fin";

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
            car.Select(OpeningIndex.Keep);
            var coinTotal = OpeningCounts.Total(OpeningData.KindCoins);
            var gemTotal = OpeningCounts.Total(OpeningData.KindGems);
            coins.text = $"+{coinTotal} {OpeningData.KindCoins}";
            gems.text = $"+{gemTotal} {OpeningData.KindGems}";
            coins.gameObject.SetActive(coinTotal > 0);
            gems.gameObject.SetActive(gemTotal > 0);
            coins.transform.parent.gameObject.SetActive(coinTotal > 0 || gemTotal > 0);
            items.parent.gameObject.SetActive(OpeningCounts.ItemIds().Count > 0);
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
            foreach (var id in OpeningCounts.ItemIds())
            {
                var copy = Instantiate(itemTemplate, items);
                copy.SetActive(true);
                rows.Add(copy);
                var row = copy.GetComponent<FinItemRow>();
                row.Show(
                    id,
                    OpeningCatalog.ItemName(id),
                    OpeningCounts.Quantity(id));
            }
        }

        void ShowCar(string choice)
        {
            car.Select(OpeningIndex.FromChoice(choice));
        }

        void PickCar(int index)
        {
            OpeningChoices.SetCar(OpeningIndex.ToChoice(
                index,
                OpeningChoices.Recycle));
        }
    }
}
