// Les totaux du tirage en cours : coins et gems, items distincts et quantité de chaque item.
using System.Collections.Generic;

namespace Project.Boxes.Opening.Data
{
    public static class OpeningCounts
    {
        public static int Total(string kind)
        {
            var total = 0;
            foreach (var carton in OpeningData.Cartons)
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
            foreach (var carton in OpeningData.Cartons)
            {
                if (carton.kind == OpeningData.KindItem && !ids.Contains(carton.id))
                {
                    ids.Add(carton.id);
                }
            }
            return ids;
        }

        public static int Quantity(string id)
        {
            var quantity = 0;
            foreach (var carton in OpeningData.Cartons)
            {
                if (carton.kind == OpeningData.KindItem && carton.id == id)
                {
                    quantity++;
                }
            }
            return quantity;
        }
    }
}
