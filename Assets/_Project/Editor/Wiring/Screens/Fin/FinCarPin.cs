using Project.Editor.Wiring.Tools;
using UnityEngine;

namespace Project.Editor.Wiring.Screens.Fin
{
    public static class FinCarPin
    {
        const float Height = 164f;
        const float Gap = 8f;

        public static void Apply()
        {
            Prefabs.Edit(
                Paths.Fin,
                Pin);
        }

        static void Pin(GameObject root)
        {
            var body = Prefabs.Find(
                root.transform,
                "Column/Body");
            var car = body.Find("Voiture");
            if (car == null)
            {
                car = Prefabs.Find(
                    body,
                    "Scroll/Content/Voiture");
            }
            var rect = (RectTransform)car;
            rect.SetParent(
                body,
                false);
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0f, Height);
            var scroll = (RectTransform)Prefabs.Find(
                body,
                "Scroll");
            scroll.offsetMax = new Vector2(0f, -(Height + Gap));
            Prefabs.Find(
                body,
                "Voiture/Choice/Keep");
            Prefabs.Find(
                body,
                "Voiture/Choice/Scrap");
        }
    }
}
