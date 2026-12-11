using Project.Boxes.Opening.Screens;
using Project.Editor.Wiring.Tools;
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Editor.Wiring.Screens.Fin
{
    public static class FinRows
    {
        public static RectTransform Scroll(Transform body)
        {
            var scroll = Rects.Child(
                body,
                "Scroll");
            Rects.Stretch(
                scroll,
                new Vector2(0f, 92f),
                Vector2.zero);
            scroll.SetAsFirstSibling();
            scroll.gameObject.AddComponent<Image>().color = Color.clear;
            scroll.gameObject.AddComponent<RectMask2D>();
            var content = Rects.Child(
                scroll,
                "Content");
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = Vector2.zero;
            Layouts.Vertical(
                content.gameObject,
                8f,
                new RectOffset());
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var view = scroll.gameObject.AddComponent<ScrollRect>();
            view.content = content;
            view.horizontal = false;
            view.movementType = ScrollRect.MovementType.Clamped;
            return content;
        }

        public static Transform Items(Transform items)
        {
            Layouts.Vertical(
                items.gameObject,
                4f,
                new RectOffset(
                    12,
                    12,
                    40,
                    12));
            items.Find("Label 0").gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var rows = Rects.Child(
                items,
                "Rows");
            Layouts.Vertical(
                rows.gameObject,
                4f,
                new RectOffset());
            return rows;
        }

        public static GameObject Row(
            Transform rows,
            Transform model)
        {
            model.SetParent(
                rows,
                false);
            model.name = "RowTemplate";
            Layouts.Horizontal(
                model.gameObject,
                8f).padding = new RectOffset(
                    12,
                    12,
                    0,
                    0);
            Rects.Element(
                model.gameObject,
                -1f,
                44f,
                -1f);
            Rects.Element(
                model.Find("Label 0").gameObject,
                -1f,
                44f,
                1f);
            Object.DestroyImmediate(model.Find("Swap 1").gameObject);
            var choice = Pills(model);
            var row = model.gameObject.AddComponent<FinItemRow>();
            Prefabs.Link(
                row,
                "label",
                model.Find("Label 0").GetComponent<Text>());
            Prefabs.Link(
                row,
                "choice",
                choice);
            model.gameObject.SetActive(false);
            return model.gameObject;
        }

        static Choice Pills(Transform row)
        {
            var holder = Rects.Child(
                row,
                "Choice");
            Layouts.Horizontal(
                holder.gameObject,
                8f);
            Rects.Element(
                holder.gameObject,
                188f,
                44f,
                -1f);
            var keep = Pill(
                holder,
                "Keep",
                "Garder");
            var sell = Pill(
                holder,
                "Sell",
                "Vendre");
            var choice = holder.gameObject.AddComponent<Choice>();
            Prefabs.LinkList(
                choice,
                "options",
                new Object[]
                {
                    keep,
                    sell
                });
            return choice;
        }

        static Button Pill(
            Transform holder,
            string name,
            string text)
        {
            var pill = Makers.Instance(
                Paths.Pill,
                holder,
                name);
            Rects.Element(
                pill,
                90f,
                44f,
                -1f);
            pill.transform.Find("Label 0").GetComponent<Text>().text = text;
            return pill.GetComponent<Button>();
        }
    }
}
