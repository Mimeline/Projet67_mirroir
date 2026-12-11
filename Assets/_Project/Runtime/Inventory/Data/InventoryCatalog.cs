// L'inventaire : chaque item du catalogue (onglet Items) croisé avec la sauvegarde (items et seen).
// Un item non vu cache son nom et sa rareté ; un libellé vide du Sheet devient « Lorem ipsum ».
using System.Collections.Generic;
using Project.Save;
using Project.Sheets;

namespace Project.Inventory.Data
{
    public static class InventoryCatalog
    {
        public const string Tab = "Items";
        public const string Hidden = "?";
        public const string Missing = "Lorem ipsum";

        public static List<InventoryEntry> Entries(SaveState state)
        {
            var entries = new List<InventoryEntry>();
            var table = SheetStore.Table(Tab);
            if (table == null)
            {
                return entries;
            }
            var data = state != null ? state.data : null;
            for (var row = 0; row < table.Count; row++)
            {
                entries.Add(Read(
                    table,
                    row,
                    data));
            }
            return entries;
        }

        public static int Collected(List<InventoryEntry> entries)
        {
            var count = 0;
            foreach (var entry in entries)
            {
                if (entry.seen)
                {
                    count++;
                }
            }
            return count;
        }

        static InventoryEntry Read(
            SheetTable table,
            int row,
            SaveData data)
        {
            var id = table.Cell(row, "id");
            var seen = InventoryOwned.IsSeen(data, id);
            return new InventoryEntry
            {
                id = id,
                seen = seen,
                name = seen ? Label(table.Cell(row, "name")) : Hidden,
                rarity = seen ? Label(table.Cell(row, "rarity")) : Hidden,
                quantity = seen ? InventoryOwned.Quantity(data, id) : 0
            };
        }

        static string Label(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return Missing;
            }
            return text;
        }
    }
}
