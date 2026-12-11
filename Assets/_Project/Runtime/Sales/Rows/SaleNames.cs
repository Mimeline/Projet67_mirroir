// Le nom des voitures mises en vente : retenu à la mise en vente (la vente ne garde que l'identifiant), lu dans l'onglet Cars.
using System.Collections.Generic;
using Project.Boxes.Opening.Data;
using Project.Save;
using UnityEngine;

namespace Project.Sales.Rows
{
    public static class SaleNames
    {
        const string Fallback = "Voiture n°";

        static readonly Dictionary<string, string> Known = new Dictionary<string, string>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            Known.Clear();
        }

        public static void Remember(string car)
        {
            var cars = SaveSync.Current?.data?.cars;
            for (var index = 0; cars != null && index < cars.Length; index++)
            {
                var name = OpeningCatalog.CarName(cars[index].model);
                if (cars[index].id.ToString() == car && name != "")
                {
                    Known[car] = name;
                }
            }
        }

        public static string Of(string car)
        {
            return Known.TryGetValue(car, out var name) ? name : Fallback + car;
        }
    }
}
