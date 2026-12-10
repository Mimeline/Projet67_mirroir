// Met en valeur l'onglet de la pièce courante dans la barre du bas.
// S'abonne à l'événement Changed du RoomPager.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Lobby
{
    public class PagerTabs : MonoBehaviour
    {
        [SerializeField] List<Image> backgrounds = new List<Image>();
        [SerializeField] List<Text> labels = new List<Text>();
        [SerializeField] Color activeBackground = new Color(0.22f, 0.22f, 0.29f);
        [SerializeField] Color activeLabel = new Color(1f, 0.77f, 0.19f);
        [SerializeField] Color idleLabel = new Color(1f, 1f, 1f, 0.7f);

        void OnEnable()
        {
            RoomPager.Changed += Mark;
        }

        void OnDisable()
        {
            RoomPager.Changed -= Mark;
        }

        public void Register(Image background, Text label)
        {
            backgrounds.Add(background);
            labels.Add(label);
        }

        public void Mark(int room)
        {
            for (var index = 0; index < backgrounds.Count; index++)
            {
                var active = index == room;
                backgrounds[index].color = active ? activeBackground : Color.clear;
                labels[index].color = active ? activeLabel : idleLabel;
            }
        }
    }
}
