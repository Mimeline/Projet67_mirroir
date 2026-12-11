using System.Collections.Generic;
using Project.Common.Colors;
using Project.Editor.Wiring.Tools;
using Project.Inventory;
using Project.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Editor.Wiring.Screens.Inventory
{
    public static class InventoryCardWiring
    {
        public static InventoryCard BuildCard(
            Transform grid,
            Text source,
            Image model)
        {
            var rect = Rects.Child(
                grid,
                "CardTemplate");
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = model.sprite;
            image.type = model.type;
            image.color = model.color;
            var card = rect.gameObject.AddComponent<InventoryCard>();
            Silhouette(
                card,
                rect);
            Line(
                card,
                "nameLabel",
                source,
                -72f,
                16);
            Line(
                card,
                "quantityLabel",
                source,
                -96f,
                14);
            var tag = Makers.Instance(
                Paths.Tag,
                rect,
                "Tag 0");
            Rects.Place(
                (RectTransform)tag.transform,
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 24f),
                new Vector2(92f, 26f));
            var rarity = tag.transform.Find("Label 0").GetComponent<Text>();
            rarity.text = "Lorem";
            Prefabs.Link(
                card,
                "rarityLabel",
                rarity);
            rect.gameObject.SetActive(false);
            return card;
        }

        static void Silhouette(
            InventoryCard card,
            Transform rect)
        {
            var silhouette = Rects.Child(
                rect,
                "Silhouette");
            Rects.Place(
                silhouette,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -32f),
                new Vector2(92f, 44f));
            var picture = silhouette.gameObject.AddComponent<Image>();
            picture.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Paths.Silhouette);
            picture.color = Palette.Secondary;
            picture.preserveAspect = true;
            picture.raycastTarget = false;
            Prefabs.Link(
                card,
                "silhouette",
                silhouette.gameObject);
        }

        static void Line(
            InventoryCard card,
            string field,
            Text source,
            float y,
            int size)
        {
            var label = Makers.Label(
                card.transform,
                field,
                source,
                "Lorem");
            label.fontSize = size;
            Rects.Place(
                (RectTransform)label.transform,
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0f, y),
                new Vector2(-16f, 19f));
            Prefabs.Link(
                card,
                field,
                label);
        }
    }
}
