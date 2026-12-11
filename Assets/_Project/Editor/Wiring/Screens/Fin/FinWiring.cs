using Project.Boxes;
using Project.Boxes.Opening.Screens;
using Project.Editor.Wiring.Tools;
using Project.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Editor.Wiring.Screens
{
    public static class FinWiring
    {
        public static void Apply()
        {
            Prefabs.Edit(
                Paths.Fin,
                Wire);
        }

        static void Wire(GameObject root)
        {
            if (root.GetComponent<FinScreen>() != null)
            {
                return;
            }
            var body = Prefabs.Find(
                root.transform,
                "Column/Body");
            var screen = root.AddComponent<FinScreen>();
            FinFields.Texts(
                screen,
                body);
            var voiture = body.Find("Voiture");
            var items = body.Find("Items");
            var gains = body.Find("Gains");
            Prefabs.Link(
                screen,
                "carPanel",
                voiture.gameObject);
            var choice = FinFields.ReorderChoice(voiture);
            Prefabs.Link(
                screen,
                "car",
                choice);
            Object.DestroyImmediate(items.Find("Phare").gameObject);
            Object.DestroyImmediate(items.Find("Jante").gameObject);
            Object.DestroyImmediate(body.Find("Spacer").gameObject);
            var rows = FinRows.Items(items);
            var model = FinRows.Row(
                rows,
                items.Find("Pare-chocs"));
            Prefabs.Link(
                screen,
                "items",
                rows);
            Prefabs.Link(
                screen,
                "itemTemplate",
                model);
            FinFields.Finish(body);
            Stack(
                body,
                voiture,
                items,
                gains);
        }

        static void Stack(
            Transform body,
            Transform voiture,
            Transform items,
            Transform gains)
        {
            var content = FinRows.Scroll(body);
            voiture.SetParent(
                content,
                false);
            items.SetParent(
                content,
                false);
            gains.SetParent(
                content,
                false);
            Rects.Element(
                voiture.gameObject,
                -1f,
                164f,
                -1f);
            Rects.Element(
                gains.gameObject,
                -1f,
                71f,
                -1f);
        }
    }
}
