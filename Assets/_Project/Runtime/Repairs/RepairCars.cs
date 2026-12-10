// Les voitures du garage proposées à l'écran de sélection, lues dans la sauvegarde.
using System.Collections.Generic;
using Project.Save;
using Project.UI;

namespace Project.Repairs
{
    public static class RepairCars
    {
        public static ItemChoice[] Items()
        {
            var items = new List<ItemChoice>();
            var cars = SaveSync.Current?.data?.cars;
            for (var index = 0; cars != null && index < cars.Length; index++)
            {
                items.Add(new ItemChoice
                {
                    id = cars[index].id.ToString(),
                    title = "Voiture n°" + cars[index].id,
                    detail = ""
                });
            }
            return items.ToArray();
        }
    }
}
