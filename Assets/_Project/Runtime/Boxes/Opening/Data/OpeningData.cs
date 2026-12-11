// Le tirage en cours (opening de la sauvegarde) : cartons, voiture.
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

        public static bool HasDraw
        {
            get
            {
                return Cartons.Length > 0 || HasCar;
            }
        }

        public static SaveDrawnCar Car
        {
            get
            {
                return HasCar ? Current.car : null;
            }
        }
    }
}
