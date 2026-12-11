// L'écran de sélection d'item : une grille, toucher un item le choisit et ramène à la pièce d'origine.
// Réutilisable : le contexte fournit les items, la pièce de retour et ce qu'il fait du choix.
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public class ItemSelect : MonoBehaviour
    {
        public const string ScreenName = "item-select";

        [SerializeField] Transform grid;
        [SerializeField] Button template;
        [SerializeField] Button back;
        [SerializeField] GameObject empty;

        public static void Open(
            ItemChoice[] items,
            Action<string> chosen,
            int room)
        {
            var screen = FindFirstObjectByType<ItemSelect>(FindObjectsInactive.Include);
            ScreenRouter.Instance.Open(ScreenName);
            screen.Show(
                items,
                chosen,
                room);
            DialogRules.Set(DialogRules.Remote);
        }

        void Show(
            ItemChoice[] items,
            Action<string> chosen,
            int room)
        {
            Clear();
            empty.SetActive(items.Length == 0);
            back.onClick.RemoveAllListeners();
            back.onClick.AddListener(() => ScreenRouter.Instance.Back(room));
            for (var index = 0; index < items.Length; index++)
            {
                Add(
                    items[index],
                    index,
                    chosen,
                    room);
            }
        }

        void Clear()
        {
            for (var index = grid.childCount - 1; index >= 0; index--)
            {
                var child = grid.GetChild(index).gameObject;
                if (child != template.gameObject)
                {
                    DestroyImmediate(child);
                }
            }
        }

        void Add(
            ItemChoice item,
            int index,
            Action<string> chosen,
            int room)
        {
            var card = Instantiate(template, grid);
            card.name = "Item " + index;
            card.gameObject.SetActive(true);
            var labels = card.GetComponentsInChildren<Text>(true);
            labels[0].text = item.title;
            labels[1].text = item.detail;
            card.transform.Find("Photo").GetComponent<Image>().sprite = item.image;
            card.onClick.AddListener(() => Pick(
                item.id,
                chosen,
                room));
        }

        static void Pick(
            string id,
            Action<string> chosen,
            int room)
        {
            ScreenRouter.Instance.Back(room);
            chosen(id);
        }
    }
}
