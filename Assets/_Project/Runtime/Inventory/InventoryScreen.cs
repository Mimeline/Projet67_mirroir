// L'écran « inventaire » : une carte par item du catalogue et le compteur x/y collectés ; se rafraîchit à chaque sauvegarde.
// Roue de chargement pendant la lecture du Sheet ; l'objet empty s'affiche si le catalogue est vide.
using System.Collections;
using Project.Inventory.Data;
using Project.Save;
using Project.Sheets;
using Project.UI;
using Project.UI.Loading;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Inventory
{
    public class InventoryScreen : MonoBehaviour
    {
        public const string ScreenName = "inventaire";

        [SerializeField] Transform grid;
        [SerializeField] InventoryCard template;
        [SerializeField] Text counter;
        [SerializeField] Spinner loading;
        [SerializeField] GameObject empty;

        bool loaded;

        public static void Open()
        {
            ScreenRouter.Instance.Open(ScreenName);
        }

        void OnEnable()
        {
            loaded = false;
            empty.SetActive(false);
            loading.Show();
            SaveSync.Changed += Rebuild;
            StartCoroutine(Load());
        }

        void OnDisable()
        {
            SaveSync.Changed -= Rebuild;
        }

        IEnumerator Load()
        {
            yield return SheetStore.Load(InventoryCatalog.Tab);
            loaded = true;
            loading.Hide();
            Rebuild(SaveSync.Current);
        }

        void Rebuild(SaveState state)
        {
            if (!loaded)
            {
                return;
            }
            for (var index = grid.childCount - 1; index >= 0; index--)
            {
                var child = grid.GetChild(index).gameObject;
                if (child != template.gameObject)
                {
                    DestroyImmediate(child);
                }
            }
            var entries = InventoryCatalog.Entries(state);
            foreach (var entry in entries)
            {
                var card = Instantiate(template, grid);
                card.gameObject.SetActive(true);
                card.Show(entry);
            }
            empty.SetActive(entries.Count == 0);
            counter.text = InventoryCatalog.Collected(entries) + "/" + entries.Count + " collectés";
        }
    }
}
