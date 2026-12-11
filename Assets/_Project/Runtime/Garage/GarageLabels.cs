// Le nom d'une voiture du garage, lu dans le Sheet ; rareté et état viennent de Common/Labels.
using Project.Boxes.Opening.Data;
using Project.Inventory.Data;

namespace Project.Garage
{
    public static class GarageLabels
    {
        public static string CarName(string model)
        {
            var name = OpeningCatalog.CarName(model);
            return string.IsNullOrEmpty(name) ? InventoryCatalog.Missing : name;
        }
    }
}
