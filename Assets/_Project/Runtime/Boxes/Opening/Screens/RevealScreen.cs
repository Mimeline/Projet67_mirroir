// L'écran de révélation : la voiture tirée, avec son modèle, sa rareté, son état et l'état de ses quatre éléments.
// Sans voiture tirée, l'écran ne remplit rien.
using Project.Boxes.Opening.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Boxes.Opening.Screens
{
    public class RevealScreen : MonoBehaviour
    {
        [SerializeField] Text model;
        [SerializeField] Text rarity;
        [SerializeField] Text state;
        [SerializeField] Text windshield;
        [SerializeField] Text engine;
        [SerializeField] Text body;
        [SerializeField] Text tires;

        void OnEnable()
        {
            var car = OpeningData.Car;
            if (car == null)
            {
                return;
            }
            model.text = OpeningCatalog.CarName(car.model);
            rarity.text = car.rarity;
            state.text = car.state;
            windshield.text = car.windshield;
            engine.text = car.engine;
            body.text = car.body;
            tires.text = car.tires;
        }
    }
}
