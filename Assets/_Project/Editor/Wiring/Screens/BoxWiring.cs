using Project.Boxes.Opening.Screens;
using Project.Editor.Wiring.Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Editor.Wiring.Screens
{
    public static class BoxWiring
    {
        public static void Apply()
        {
            Prefabs.Edit(
                Paths.Box,
                Wire);
        }

        static void Wire(GameObject root)
        {
            if (root.GetComponent<BoxScreen>() != null)
            {
                return;
            }
            var body = Prefabs.Find(
                root.transform,
                "Column/Body");
            var cartons = Prefabs.Find(
                body,
                "Cartons");
            var template = MakeTemplate(
                cartons,
                body);
            Layouts.Grid(
                cartons.gameObject,
                new Vector2(112f, 150f),
                12f,
                3);
            var loading = Makers.Spinner(
                body,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Color(1f, 0.77254903f, 0.19215687f, 1f));
            var screen = root.AddComponent<BoxScreen>();
            Prefabs.Link(
                screen,
                "row",
                cartons);
            Prefabs.Link(
                screen,
                "template",
                template);
            Prefabs.Link(
                screen,
                "loading",
                loading);
            for (var index = 0; index < 6; index++)
            {
                Object.DestroyImmediate(cartons.Find("Carton " + index).gameObject);
            }
        }

        static GameObject MakeTemplate(
            Transform cartons,
            Transform body)
        {
            var model = Object.Instantiate(
                cartons.Find("Carton 0").gameObject,
                body);
            model.name = "Carton modèle";
            var rect = (RectTransform)model.transform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            var view = model.AddComponent<CartonView>();
            Prefabs.Link(
                view,
                "content",
                Prefabs.Find(
                    model.transform,
                    "Loot/Label 2").GetComponent<Text>());
            model.SetActive(false);
            return model;
        }
    }
}
