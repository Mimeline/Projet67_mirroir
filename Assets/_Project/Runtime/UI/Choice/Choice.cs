// Choix entre plusieurs boutons : le bouton touché devient actif, les autres deviennent inactifs.
// L'option de départ est réglée par selected ; Changed prévient à chaque sélection (index du bouton).
using System;
using Project.Common.Colors;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public class Choice : MonoBehaviour
    {
        [SerializeField] Button[] options;
        [SerializeField] int selected;

        public event Action<int> Changed;

        void Awake()
        {
            for (var index = 0; index < options.Length; index++)
            {
                var chosen = index;
                options[index].onClick.AddListener(() => Select(chosen));
            }
        }

        void OnEnable()
        {
            Paint(selected);
        }

        public int Selected
        {
            get
            {
                return selected;
            }
        }

        public void Select(int index)
        {
            selected = index;
            Paint(index);
            Changed?.Invoke(index);
        }

        void Paint(int index)
        {
            for (var option = 0; option < options.Length; option++)
            {
                var chosen = option == index;
                options[option].targetGraphic.color = chosen ? Palette.Gold : Palette.Secondary;
                options[option].GetComponentInChildren<Text>().color = chosen ? Palette.OnGold : Palette.OnSecondary;
            }
        }
    }
}
