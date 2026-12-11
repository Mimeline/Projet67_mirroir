using Project.Common.Colors;
using Project.UI.Loading;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Editor.Wiring.Tools
{
    public static class Makers
    {
        public static Spinner Spinner(
            Transform parent,
            Vector2 anchor,
            Vector2 position,
            Color color)
        {
            var rect = Rects.Child(
                parent,
                "Spinner");
            Rects.Place(
                rect,
                anchor,
                anchor,
                position,
                new Vector2(24f, 24f));
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Paths.SpinnerIcon);
            image.color = color;
            image.raycastTarget = false;
            image.preserveAspect = true;
            var spinner = rect.gameObject.AddComponent<Spinner>();
            rect.gameObject.SetActive(false);
            return spinner;
        }

        public static Text Label(
            Transform parent,
            string name,
            Text source,
            string content)
        {
            var rect = Rects.Child(
                parent,
                name);
            var label = rect.gameObject.AddComponent<Text>();
            label.font = source.font;
            label.fontSize = source.fontSize;
            label.color = source.color;
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;
            label.text = content;
            return label;
        }

        public static Text Error(
            Transform parent,
            string name,
            Text source)
        {
            var error = Label(
                parent,
                name,
                source,
                "Lorem ipsum");
            error.fontSize = 14;
            error.color = Palette.Error;
            return error;
        }

        public static GameObject Instance(
            string path,
            Transform parent,
            string name)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var created = (GameObject)PrefabUtility.InstantiatePrefab(
                asset,
                parent);
            created.name = name;
            return created;
        }
    }
}
