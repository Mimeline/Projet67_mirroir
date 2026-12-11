using Project.Boxes.Opening.Screens;
using Project.Editor.Wiring.Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Editor.Wiring.Screens.Box
{
    public static class BoxWiring
    {
        public static void Apply()
        {
            Prefabs.Edit(
                Paths.Box,
                Wire,
                typeof(BoxScreen));
            Prefabs.Edit(
                Paths.Box,
                Complete);
        }

        static void Wire(GameObject root)
        {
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

        static void Complete(GameObject root)
        {
            var body = Prefabs.Find(
                root.transform,
                "Column/Body");
            var view = Prefabs.Find(
                body,
                "CartonTemplate").GetComponent<CartonView>();
            var kind = Prefabs.Find(
                view.transform,
                "Loot/Label 1").GetComponent<Text>();
            Prefabs.Link(
                view,
                "kind",
                kind);
            Prefabs.Link(
                view,
                "icon",
                Prefabs.Find(
                    view.transform,
                    "Loot/Icon").GetComponent<Image>());
            Prefabs.Link(
                root.GetComponent<BoxScreen>(),
                "error",
                BoxError.Ensure(
                    body,
                    kind).gameObject);
        }

        static GameObject MakeTemplate(
            Transform cartons,
            Transform body)
        {
            var model = Object.Instantiate(
                cartons.Find("Carton 0").gameObject,
                body);
            model.name = "CartonTemplate";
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
