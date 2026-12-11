// Le tirage en cours (opening de la sauvegarde) : cartons, voiture, totaux des coins et des gems, items distincts.
using System.Collections.Generic;
using Project.Save;

namespace Project.Boxes.Opening.Data
{
    public static class OpeningData
    {
        public const string KindItem = "item";
        public const string KindCoins = "coins";
        public const string KindGems = "gems";

        public static SaveOpening Current
        {
            get
            {
                return SaveSync.Current?.data?.opening;
            }
        }

        public static SaveCarton[] Cartons
        {
            get
            {
                return Current?.cartons ?? new SaveCarton[0];
            }
        }

        public static bool HasCar
        {
            get
            {
                var car = Current?.car;
                return car != null && !string.IsNullOrEmpty(car.model);
            }
        }

        public static SaveDrawnCar Car
        {
            get
            {
                return HasCar ? Current.car : null;
            }
        }

        public static int Total(string kind)
        {
            var total = 0;
            foreach (var carton in Cartons)
            {
                if (carton.kind == kind)
                {
                    total += carton.amount;
                }
            }
            return total;
        }

        public static List<string> ItemIds()
        {
            var ids = new List<string>();
            foreach (var carton in Cartons)
            {
                if (carton.kind == KindItem && !ids.Contains(carton.id))
                {
                    ids.Add(carton.id);
                }
            }
            return ids;
        }

        public static int Quantity(string id)
        {
            var quantity = 0;
            foreach (var carton in Cartons)
            {
                if (carton.kind == KindItem && carton.id == id)
                {
                    quantity++;
                }
            }
            return quantity;
        }
    }
}
