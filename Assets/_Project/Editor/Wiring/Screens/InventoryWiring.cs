using System.Collections.Generic;
using Project.Editor.Wiring.Tools;
using Project.Inventory;
using Project.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Editor.Wiring.Screens
{
    public static class InventoryWiring
    {
        public static void Apply()
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(Paths.Inventory) == null)
            {
                if (!AssetDatabase.IsValidFolder(Paths.Screens + "Inventory"))
                {
                    AssetDatabase.CreateFolder(
                        Paths.Screens.TrimEnd('/'),
                        "Inventory");
                }
                AssetDatabase.CopyAsset(
                    Paths.ChoicePage,
                    Paths.Inventory);
            }
            Prefabs.Edit(
                Paths.Inventory,
                Wire);
        }

        static void Wire(GameObject root)
        {
            if (root.GetComponent<InventoryScreen>() != null)
            {
                return;
            }
            root.name = "inventaire";
            root.GetComponent<ScreenPage>().Setup("inventaire");
            var body = Prefabs.Find(
                root.transform,
                "Column/Body");
            var content = Prefabs.Find(
                body,
                "Scroll/Content");
            var counter = content.Find("Section").GetComponent<Text>();
            counter.gameObject.name = "Counter";
            counter.text = "Lorem ipsum";
            Prefabs.Find(
                root.transform,
                "Column/Title").GetComponent<Text>().text = "Lorem ipsum.";
            var grid = content.Find("Rarities");
            var card = InventoryCardWiring.BuildCard(
                grid,
                counter,
                grid.GetChild(0).GetComponent<Image>());
            var doomed = new List<GameObject>();
            Collect(
                doomed,
                content,
                counter.transform,
                grid);
            Collect(
                doomed,
                grid,
                card.transform,
                null);
            doomed.ForEach(Object.DestroyImmediate);
            grid.name = "Grid";
            Fields(
                root,
                body,
                counter,
                card);
        }

        static void Collect(
            List<GameObject> doomed,
            Transform parent,
            Transform keepFirst,
            Transform keepSecond)
        {
            foreach (Transform child in parent)
            {
                if (child != keepFirst && child != keepSecond)
                {
                    doomed.Add(child.gameObject);
                }
            }
        }

        static void Fields(
            GameObject root,
            Transform body,
            Text counter,
            InventoryCard card)
        {
            var screen = root.AddComponent<InventoryScreen>();
            Prefabs.Link(
                screen,
                "grid",
                card.transform.parent);
            Prefabs.Link(
                screen,
                "template",
                card);
            Prefabs.Link(
                screen,
                "counter",
                counter);
            Prefabs.Link(
                screen,
                "loading",
                Makers.Spinner(
                    body,
                    new Vector2(0.5f, 0.5f),
                    Vector2.zero,
                    new Color(1f, 0.77254903f, 0.19215687f, 1f)));
            var empty = Makers.Label(
                body,
                "Empty",
                counter,
                "Lorem ipsum.");
            empty.fontSize = 18;
            Rects.Place(
                (RectTransform)empty.transform,
                new Vector2(0f, 0.5f),
                new Vector2(1f, 0.5f),
                Vector2.zero,
                new Vector2(0f, 24f));
            empty.gameObject.SetActive(false);
            Prefabs.Link(
                screen,
                "empty",
                empty.gameObject);
        }
    }
}
