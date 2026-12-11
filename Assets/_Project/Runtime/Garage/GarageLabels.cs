// Les libellés d'une voiture du garage : nom du Sheet, rareté et état de la sauvegarde.
using Project.Boxes.Opening.Data;
using Project.Inventory.Data;

namespace Project.Garage
{
    public static class GarageLabels
    {
        public static string CarName(string model)
        {
            return Or(OpeningCatalog.CarName(model));
        }

        public static string Rarity(string rarity)
        {
            switch (rarity)
            {
                case "common":
                    return "Commune";
                case "rare":
                    return "Rare";
                default:
                    return InventoryCatalog.Missing;
            }
        }

        public static string State(string state)
        {
            switch (state)
            {
                case "damaged":
                    return "Cassée";
                case "wreck":
                    return "Épave";
                default:
                    return InventoryCatalog.Missing;
            }
        }

        static string Or(string text)
        {
            return string.IsNullOrEmpty(text) ? InventoryCatalog.Missing : text;
        }
    }
}
