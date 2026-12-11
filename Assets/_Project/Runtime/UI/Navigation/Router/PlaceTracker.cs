// Lieu courant du joueur : le nom de l'écran ouvert, sinon « room:N » pour la pièce affichée.
// S'abonne avant le chargement de la scène aux changements d'écran et de pièce.
using System;
using UnityEngine;

namespace Project.UI
{
    public static class PlaceTracker
    {
        public const string RoomPrefix = "room:";

        static string screen = "";
        static int room = -1;

        public static event Action Changed;

        public static string Current
        {
            get { return screen != "" ? screen : RoomPrefix + room; }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Subscribe()
        {
            screen = "";
            room = -1;
            ScreenRouter.Changed -= OnScreen;
            RoomPager.Changed -= OnRoom;
            ScreenRouter.Changed += OnScreen;
            RoomPager.Changed += OnRoom;
        }

        static void OnScreen(string screenName)
        {
            screen = screenName ?? "";
            Changed?.Invoke();
        }

        static void OnRoom(int index)
        {
            room = index;
            Changed?.Invoke();
        }
    }
}
