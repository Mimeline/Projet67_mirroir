// Les mots français de la rareté et de l'état d'une voiture, définis une seule fois pour le garage, la révélation et la fin.
using Project.Inventory.Data;

namespace Project.Common.Labels
{
    public static class CarLabels
    {
        public const string Wreck = "wreck";
        public const string Damaged = "damaged";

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
                case Damaged:
                    return "Cassée";
                case Wreck:
                    return "Épave";
                default:
                    return InventoryCatalog.Missing;
            }
        }
    }
}
