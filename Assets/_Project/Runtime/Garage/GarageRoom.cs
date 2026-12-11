// La pièce garage : une voiture de la sauvegarde par place (numéro de place = rang dans `slots`, à partir de 1).
// Se rafraîchit à chaque sauvegarde reçue ; l'objet empty s'affiche quand il n'y a aucune voiture, et la place sans fiche (lastPlace) se cache alors.
using System.Collections;
using Project.Boxes.Opening.Data;
using Project.Save;
using Project.Sheets;
using UnityEngine;

namespace Project.Garage
{
    public class GarageRoom : MonoBehaviour
    {
        [SerializeField] GarageSlot[] slots;
        [SerializeField] GameObject empty;
        [SerializeField] GameObject lastPlace;

        bool loaded;

        void OnEnable()
        {
            loaded = false;
            SaveSync.Changed += Rebuild;
            StartCoroutine(Load());
        }

        void OnDisable()
        {
            SaveSync.Changed -= Rebuild;
        }

        IEnumerator Load()
        {
            yield return SheetStore.Load(OpeningCatalog.CarsTab);
            loaded = true;
            Rebuild(SaveSync.Current);
        }

        void Rebuild(SaveState state)
        {
            if (!loaded)
            {
                return;
            }
            var cars = state != null && state.data != null ? state.data.cars : null;
            foreach (var slot in slots)
            {
                slot.Hide();
            }
            var count = cars != null ? cars.Length : 0;
            for (var index = 0; index < count; index++)
            {
                var place = cars[index].slot - 1;
                if (place >= 0 && place < slots.Length)
                {
                    slots[place].Show(cars[index]);
                }
            }
            empty.SetActive(count == 0);
            lastPlace.SetActive(count > 0);
        }
    }
}
