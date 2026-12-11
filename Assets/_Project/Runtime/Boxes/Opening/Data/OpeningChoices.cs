// Les choix de la fin de box : la voiture (garder ou recycler) et chaque item (garder ou vendre), réglés par l'écran de fin.
// Sans voiture tirée, Car vaut null et reste nul : le recyclage ne s'applique pas.
using System;
using System.Collections.Generic;
using Project.Common.Labels;
using Project.Save;

namespace Project.Boxes.Opening.Data
{
    public static class OpeningChoices
    {
        public const string Keep = "keep";
        public const string Sell = "sell";
        public const string Recycle = "recycle";

        static readonly Dictionary<string, string> items = new Dictionary<string, string>();

        public static event Action<string> CarChanged;

        public static string Car { get; private set; }

        public static Dictionary<string, string> Items
        {
            get
            {
                return items;
            }
        }

        public static string DefaultCar(string state)
        {
            return state == CarLabels.Wreck ? Recycle : Keep;
        }

        public static void Begin(SaveDrawnCar drawn)
        {
            Car = drawn != null ? DefaultCar(drawn.state) : null;
            items.Clear();
        }

        public static void SetCar(string choice)
        {
            if (Car == null || Car == choice)
            {
                return;
            }
            Car = choice;
            CarChanged?.Invoke(choice);
        }

        public static void SetItem(string id, string choice)
        {
            items[id] = choice;
        }
    }
}
