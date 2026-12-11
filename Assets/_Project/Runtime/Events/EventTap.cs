// Valide l'étape courante d'un tap sur l'écran quand elle n'a pas de main (une étape avec une main ne se valide que par son interaction forcée).
// Il suit le lieu du joueur : le tap ne compte que sur le lieu de l'étape.
using Project.Events.Steps;
using Project.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project.Events
{
    public class EventTap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Create()
        {
            if (FindFirstObjectByType<EventTap>() == null)
            {
                DontDestroyOnLoad(new GameObject("EventTap", typeof(EventTap)));
            }
        }

        void Update()
        {
            var step = EventSteps.Step;
            var pointer = Pointer.current;
            if (step == null || !string.IsNullOrEmpty(step.hand) || pointer == null || !pointer.press.wasPressedThisFrame)
            {
                return;
            }
            if (PlaceTracker.Current == step.place)
            {
                EventSteps.Advance(step.step);
            }
        }
    }
}
