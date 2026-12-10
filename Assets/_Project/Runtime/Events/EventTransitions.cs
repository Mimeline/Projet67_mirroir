// Les passages d'une étape à la suivante, donnés par le serveur : quitter ou rejoindre un lieu (un écran ou une pièce) fait avancer l'event actif.
// Il suit ScreenRouter et RoomPager ; l'étape reste donc la même tant que le joueur n'a pas changé de lieu comme prévu.
using Project.UI;
using UnityEngine;

namespace Project.Events
{
    public static class EventTransitions
    {
        static string screen = "";
        static int room = -1;
        static string place = "";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Watch()
        {
            screen = "";
            room = -1;
            place = "";
            ScreenRouter.Changed -= OnScreen;
            ScreenRouter.Changed += OnScreen;
            RoomPager.Changed -= OnRoom;
            RoomPager.Changed += OnRoom;
        }

        static void OnScreen(string screenName)
        {
            screen = screenName ?? "";
            Move();
        }

        static void OnRoom(int index)
        {
            room = index;
            Move();
        }

        static async void Move()
        {
            var before = place;
            place = screen != "" ? screen : room < 0 ? "" : "room:" + room;
            var active = EventSteps.Active;
            if (active == null || before == "" || before == place)
            {
                return;
            }
            foreach (var row in active.transitions)
            {
                if (row.step == active.step && (row.from == "" || row.from == before) && (row.to == "" || row.to == place))
                {
                    await EventSteps.Advance(row.step);
                    return;
                }
            }
        }
    }
}
