using Project.Editor.Wiring.Tools;
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Editor.Wiring.Screens.Box
{
    public static class BoxError
    {
        const string Name = "Error";
        const int BackRoom = 2;

        public static Text Ensure(
            Transform body,
            Text source)
        {
            var existing = body.Find(Name);
            if (existing != null)
            {
                return existing.GetComponent<Text>();
            }
            var error = Makers.Label(
                body,
                Name,
                source,
                "Lorem ipsum");
            error.fontSize = 14;
            error.color = new Color(1f, 0.3019608f, 0.22745098f, 1f);
            error.raycastTarget = true;
            Rects.Place(
                (RectTransform)error.transform,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(358f, 20f));
            error.gameObject.AddComponent<Button>();
            error.gameObject.AddComponent<NavAction>().Setup(
                NavAction.Kind.Back,
                "",
                BackRoom);
            error.gameObject.SetActive(false);
            return error;
        }
    }
}
