using UnityEngine;
using UnityEngine.UI;

namespace Project.Editor.Wiring.Tools
{
    public static class Rects
    {
        public static RectTransform Child(
            Transform parent,
            string name)
        {
            var created = new GameObject(
                name,
                typeof(RectTransform));
            created.transform.SetParent(
                parent,
                false);
            return (RectTransform)created.transform;
        }

        public static void Place(
            RectTransform rect,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 position,
            Vector2 size)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        public static void Stretch(
            RectTransform rect,
            Vector2 offsetMin,
            Vector2 offsetMax)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        public static LayoutElement Element(
            GameObject target,
            float preferredWidth,
            float preferredHeight,
            float flexibleWidth)
        {
            var element = target.GetComponent<LayoutElement>() ?? target.AddComponent<LayoutElement>();
            element.preferredWidth = preferredWidth;
            element.preferredHeight = preferredHeight;
            element.flexibleWidth = flexibleWidth;
            return element;
        }
    }
}
