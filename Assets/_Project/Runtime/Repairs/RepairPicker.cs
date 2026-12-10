// Le choix de la voiture à réparer : un panneau plein écran, un bouton par voiture du garage, créé à l'ouverture.
// Le panneau se ferme au toucher du fond, ou après le choix d'une voiture.
using System;
using Project.Network;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Repairs
{
    public static class RepairPicker
    {
        public static async void Open(Transform from, Action<string> chosen)
        {
            try
            {
                var garage = await Game.Garage();
                var panel = Build(from);
                foreach (var car in garage.cars)
                {
                    AddCar(panel, car.id.ToString(), chosen);
                }
            }
            catch (ApiException error)
            {
                Debug.LogWarning($"Choix de voiture indisponible ({error.Code})");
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
            panel.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            panel.GetComponent<VerticalLayoutGroup>().spacing = 16f;
            panel.GetComponent<Button>().onClick.AddListener(() => UnityEngine.Object.Destroy(panel));
            return panel;
        }

        static void AddCar(GameObject panel, string id, Action<string> chosen)
        {
            var car = new GameObject(
                "Car " + id,
                typeof(RectTransform),
                typeof(Image),
                typeof(Button),
                typeof(LayoutElement));
            car.transform.SetParent(panel.transform, false);
            car.GetComponent<LayoutElement>().preferredWidth = 480f;
            car.GetComponent<LayoutElement>().preferredHeight = 120f;
            var label = new GameObject(
                "Label",
                typeof(RectTransform),
                typeof(Text));
            label.transform.SetParent(car.transform, false);
            Stretch(label.GetComponent<RectTransform>());
            var text = label.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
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
