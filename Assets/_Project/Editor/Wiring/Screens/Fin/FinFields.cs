using Project.Boxes;
using Project.Boxes.Opening.Screens;
using Project.Editor.Wiring.Tools;
using Project.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Editor.Wiring.Screens
{
    public static class FinFields
    {
        public static void Texts(
            FinScreen screen,
            Transform body)
        {
            Prefabs.Link(
                screen,
                "coins",
                body.Find("Gains/Gains/Label 0").GetComponent<Text>());
            Prefabs.Link(
                screen,
                "gems",
                body.Find("Gains/Gains/Label 1").GetComponent<Text>());
            Prefabs.Link(
                screen,
                "carName",
                body.Find("Voiture/Car/Info/Label 0").GetComponent<Text>());
            Prefabs.Link(
                screen,
                "carState",
                body.Find("Voiture/Car/Info/Tags/Tag 0/Label 0").GetComponent<Text>());
        }

        public static Choice ReorderChoice(Transform voiture)
        {
            var holder = voiture.Find("Choice");
            var choice = holder.GetComponent<Choice>();
            Prefabs.LinkList(
                choice,
                "options",
                new Object[]
                {
                    holder.Find("Keep").GetComponent<Button>(),
                    holder.Find("Scrap").GetComponent<Button>(),
                });
            var serialized = new SerializedObject(choice);
            serialized.FindProperty("selected").intValue = 0;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return choice;
        }

        public static void Finish(Transform body)
        {
            var finish = (RectTransform)body.Find("Finish");
            Rects.Place(
                finish,
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0f, 32f),
                new Vector2(0f, 64f));
            var loading = Makers.Spinner(
                finish,
                new Vector2(1f, 0.5f),
                new Vector2(-28f, 0f),
                Color.white);
            var error = Makers.Label(
                body,
                "Erreur",
                body.Find("Gains/Gains/Label 0").GetComponent<Text>(),
                "Lorem ipsum");
            error.fontSize = 14;
            error.color = new Color(1f, 0.3019608f, 0.22745098f, 1f);
            Rects.Place(
                (RectTransform)error.transform,
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0f, 78f),
                new Vector2(0f, 20f));
            error.gameObject.SetActive(false);
            var next = finish.GetComponent<StockNext>();
            Prefabs.Link(
                next,
                "loading",
                loading);
            Prefabs.Link(
                next,
                "error",
                error.gameObject);
        }
    }
}
