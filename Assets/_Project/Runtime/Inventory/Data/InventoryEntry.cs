// Un item de l'inventaire tel qu'il s'affiche : nom et rareté sont « ? » tant que l'item n'a pas été vu.
namespace Project.Inventory.Data
{
    public class InventoryEntry
    {
        public string id;
        public bool seen;
        public string name;
        public string rarity;
        public int quantity;
    }
}
