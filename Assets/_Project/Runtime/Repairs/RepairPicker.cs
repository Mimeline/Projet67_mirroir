// Le choix de la voiture à réparer : un panneau plein écran, un bouton par voiture du garage, créé à l'ouverture.
// Le panneau se ferme au toucher du fond, ou après le choix d'une voiture.
using System;
using Project.Save;
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Repairs
{
    public static class RepairPicker
    {
        static readonly Color Gold = new Color(1f, 0.77254903f, 0.19215687f, 1f);

        public static void Open(Transform from, Action<string> chosen)
        {
            var panel = Build(from);
            Action<SaveState> fill = null;
            fill = state =>
            {
                if (panel == null)
                {
                    SaveSync.Changed -= fill;
                    return;
                }
                if (state?.data?.cars == null || state.data.cars.Length == 0)
                {
                    return;
                }
                SaveSync.Changed -= fill;
                AddCars(panel, state.data.cars, chosen);
                DialogRules.Set(DialogRules.Remote);
            };
            if (SaveSync.Current?.data?.cars?.Length > 0)
            {
                AddCars(panel, SaveSync.Current.data.cars, chosen);
                return;
            }
            SaveSync.Changed += fill;
        }

        static void AddCars(GameObject panel, SaveCar[] cars, Action<string> chosen)
        {
            for (var index = 0; index < cars.Length; index++)
            {
                AddCar(panel, index, cars[index].id.ToString(), chosen);
            }
        }

        static GameObject Build(Transform from)
        {
            var canvas = from.GetComponentInParent<Canvas>().rootCanvas;
            var panel = new GameObject(
                "RepairPicker",
                typeof(RectTransform),
                typeof(Image),
                typeof(Button),
                typeof(VerticalLayoutGroup));
            panel.transform.SetParent(canvas.transform, false);
            Stretch(panel.GetComponent<RectTransform>());
            panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);
            var layout = panel.GetComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = 16f;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            panel.GetComponent<Button>().onClick.AddListener(() => UnityEngine.Object.Destroy(panel));
            return panel;
        }

        static void AddCar(GameObject panel, int index, string id, Action<string> chosen)
        {
            var car = new GameObject(
                "Car " + index,
                typeof(RectTransform),
                typeof(Image),
                typeof(Button));
            car.transform.SetParent(panel.transform, false);
            car.GetComponent<RectTransform>().sizeDelta = new Vector2(480f, 120f);
            car.GetComponent<Image>().color = Gold;
            var label = new GameObject(
                "Label",
                typeof(RectTransform),
                typeof(Text));
            label.transform.SetParent(car.transform, false);
            Stretch(label.GetComponent<RectTransform>());
            var text = label.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.black;
            text.fontSize = 36;
            text.fontStyle = FontStyle.Bold;
            text.raycastTarget = false;
            text.text = "Voiture n°" + id;
            car.GetComponent<Button>().onClick.AddListener(() =>
            {
                chosen(id);
                UnityEngine.Object.Destroy(panel);
            });
        }

        static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
