using Project.Editor.Wiring.Tools;
using Project.Garage;
using Project.Inventory.Data;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Editor.Wiring.Screens.Garage
{
    public static class GarageWiring
    {
        const string Room = "Assets/_Project/Content/Prefabs/Rooms/Room Garage.prefab";
        static readonly string[] SlotNames =
        {
            "GarageLevel 1",
            "GarageLevel 2"
        };

        public static void Apply()
        {
            Prefabs.Edit(
                Room,
                Wire,
                typeof(GarageRoom));
            AssetDatabase.SaveAssets();
        }

        static void Wire(GameObject root)
        {
            var slots = new GarageSlot[SlotNames.Length];
            for (var index = 0; index < SlotNames.Length; index++)
            {
                slots[index] = WireSlot(Prefabs.Find(
                    root.transform,
                    SlotNames[index]));
            }
            var room = root.AddComponent<GarageRoom>();
            Prefabs.LinkList(
                room,
                "slots",
                slots);
            Prefabs.Link(
                room,
                "empty",
                BuildEmpty(
                    root.transform,
                    slots[0].GetComponentInChildren<Text>(true)));
            Prefabs.Link(
                room,
                "lastPlace",
                Prefabs.Find(
                    root.transform,
                    "GarageLevel 3").gameObject);
        }

        static GarageSlot WireSlot(Transform level)
        {
            var info = Prefabs.Find(
                level,
                "Info");
            var tags = Prefabs.Find(
                info,
                "Tags");
            var slot = level.gameObject.AddComponent<GarageSlot>();
            Bind(
                slot,
                "nameLabel",
                Prefabs.Find(
                    info,
                    "Label 0"));
            Bind(
                slot,
                "rarityLabel",
                tags.GetChild(0));
            Bind(
                slot,
                "stateLabel",
                tags.GetChild(1));
            return slot;
        }

        static void Bind(
            GarageSlot slot,
            string field,
            Transform holder)
        {
            var text = holder.GetComponentInChildren<Text>(true);
            text.text = InventoryCatalog.Missing;
            Prefabs.Link(
                slot,
                field,
                text);
        }

        static GameObject BuildEmpty(
            Transform parent,
            Text model)
        {
            var created = new GameObject(
                "Empty",
                typeof(RectTransform));
            created.transform.SetParent(
                parent,
                false);
            var rect = (RectTransform)created.transform;
            rect.anchorMin = new Vector2(0.1f, 1f);
            rect.anchorMax = new Vector2(0.9f, 1f);
            rect.sizeDelta = new Vector2(0, 60);
            rect.anchoredPosition = new Vector2(0, -235);
            var text = created.AddComponent<Text>();
            text.font = model.font;
            text.fontSize = 18;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = model.color;
            text.text = InventoryCatalog.Missing;
            return created;
        }
    }
}
