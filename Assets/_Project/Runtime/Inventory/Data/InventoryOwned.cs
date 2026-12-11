// Ce que le joueur a : les items vus (seen) et leur quantité (items) dans la sauvegarde.
// Sans sauvegarde, rien n'est vu et la quantité est nulle.
using Project.Save;

namespace Project.Inventory.Data
{
    public static class InventoryOwned
    {
        public static bool IsSeen(SaveData data, string id)
        {
            if (data == null || data.seen == null)
            {
                return false;
            }
            foreach (var seen in data.seen)
            {
                if (seen.id == id)
                {
                    return true;
                }
            }
            return false;
        }

        public static int Quantity(SaveData data, string id)
        {
            if (data == null || data.items == null)
            {
                return 0;
            }
            var total = 0;
            foreach (var item in data.items)
            {
                if (item.id == id)
                {
                    total += item.qty;
                }
            }
            return total;
        }
    }
}
