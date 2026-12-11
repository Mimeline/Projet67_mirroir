// Noms des items et des voitures, lus dans les onglets Items et Cars du Sheet (chargés avant l'ouverture).
using System;
using System.Collections;
using Project.Sheets;

namespace Project.Boxes.Opening.Data
{
    public static class OpeningCatalog
    {
        public const string ItemsTab = "Items";
        public const string CarsTab = "Cars";

        public static IEnumerator Load(Action done)
        {
            yield return SheetStore.Load(ItemsTab, CarsTab);
            done();
        }

        public static string ItemName(string id)
        {
            return Cell(
                ItemsTab,
                id,
                "name");
        }

        public static string CarName(string model)
        {
            return Cell(
                CarsTab,
                model,
                "name");
        }

        static string Cell(
            string tab,
            string id,
            string column)
        {
            var table = SheetStore.Table(tab);
            if (table == null)
            {
                return "";
            }
            var rows = table.Where("id", id);
            if (rows.Count == 0)
            {
                return "";
            }
            return table.Cell(rows[0], column);
        }
    }
}
