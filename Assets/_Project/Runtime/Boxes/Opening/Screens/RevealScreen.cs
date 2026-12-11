// L'écran de révélation : la voiture tirée, avec son modèle, sa rareté, son état et l'état de ses quatre éléments.
// Sans voiture tirée, il attend que la main et les appels suivis soient terminés, valide l'étape du tuto dont le lieu est « revelation », puis passe à l'écran de fin.
using Project.Boxes.Opening.Data;
using Project.Events;
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Boxes.Opening.Screens
{
    public class RevealScreen : MonoBehaviour
    {
        public const string ScreenName = "revelation";

        [SerializeField] Text model;
        [SerializeField] Text rarity;
        [SerializeField] Text state;
        [SerializeField] Text windshield;
        [SerializeField] Text engine;
        [SerializeField] Text body;
        [SerializeField] Text tires;

        async void OnEnable()
        {
            var car = OpeningData.Car;
            if (car == null)
            {
                for (var frame = 0; frame < OpeningApi.MaxHandFrames && (Hand.Busy || EventGate.Running); frame++)
                {
                    await Awaitable.NextFrameAsync();
                }
                await Awaitable.NextFrameAsync();
                if (this == null || !isActiveAndEnabled)
                {
                    return;
                }
                EventCursor.AdvanceAt(ScreenName);
                ScreenRouter.Instance.Open(FinScreen.ScreenName);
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
