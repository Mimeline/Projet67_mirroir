// Valide l'étape courante d'un tap sur l'écran quand elle n'a pas de main (une étape avec une main ne se valide que par son interaction forcée).
// Il suit le lieu du joueur : le tap ne compte que sur le lieu de l'étape.
using Project.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project.Events
{
    public class EventTap : MonoBehaviour
    {
        string screen = "";
        int room = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Create()
        {
            if (FindFirstObjectByType<EventTap>() == null)
            {
                DontDestroyOnLoad(new GameObject("EventTap", typeof(EventTap)));
            }
        }

        void OnEnable()
        {
            ScreenRouter.Changed += OnScreen;
            RoomPager.Changed += OnRoom;
        }

        void OnDisable()
        {
            ScreenRouter.Changed -= OnScreen;
            RoomPager.Changed -= OnRoom;
        }

        void OnScreen(string screenName)
        {
            screen = screenName ?? "";
        }

        void OnRoom(int index)
        {
            room = index;
        }

        async void Update()
        {
            var step = EventSteps.Step;
            var pointer = Pointer.current;
            if (step == null || !string.IsNullOrEmpty(step.hand) || pointer == null || !pointer.press.wasPressedThisFrame)
            {
                return;
            }
            var place = screen != "" ? screen : "room:" + room;
            if (place == step.place)
            {
                await EventSteps.Advance(step.step);
            }
        }
    }
}
