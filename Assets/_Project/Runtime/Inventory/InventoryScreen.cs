// L'écran « inventaire » : une carte par item du catalogue et le compteur x/y collectés ; se rafraîchit à chaque sauvegarde.
using System.Collections;
using Project.Inventory.Data;
using Project.Save;
using Project.Sheets;
using Project.UI;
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

        public static void Open()
        {
            ScreenRouter.Instance.Open(ScreenName);
        }

        void OnEnable()
        {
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
            Rebuild(SaveSync.Current);
        }

        void Rebuild(SaveState state)
        {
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
            counter.text = InventoryCatalog.Collected(entries) + "/" + entries.Count + " collectés";
        }
    }
}
