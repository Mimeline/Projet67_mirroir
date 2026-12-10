// Les passages d'une étape à la suivante : quitter ou rejoindre un lieu (un écran ou une pièce) fait avancer le tuto.
// Il suit ScreenRouter et RoomPager ; l'étape reste donc la même tant que le joueur n'a pas changé de lieu comme prévu.
using Project.UI;
using UnityEngine;

namespace Project.Tuto
{
    public static class TutoTransitions
    {
        static readonly string[][] Table =
        {
            new[] { TutoSteps.ScrapBox, "fin", "" },
            new[] { TutoSteps.RepairBox, "fin", "" },
            new[] { TutoSteps.RepairGarage, "", "reparateur" },
            new[] { TutoSteps.RepairSpeedup, "reparateur", "" },
            new[] { TutoSteps.Sale, "", "room:2" },
            new[] { TutoSteps.Gift, "fin", "room:2" },
        };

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
            var step = TutoSteps.Current;
            if (before == "" || before == place)
            {
                return;
            }
            foreach (var row in Table)
            {
                if (row[0] == step && (row[1] == "" || row[1] == before) && (row[2] == "" || row[2] == place))
                {
                    await TutoSteps.Advance(step);
                    return;
                }
            }
        }
    }
}
