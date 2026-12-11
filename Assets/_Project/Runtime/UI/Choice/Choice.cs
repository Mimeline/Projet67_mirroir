// Choix entre plusieurs boutons : le bouton touché devient actif, les autres deviennent inactifs.
// L'option de départ est réglée par selected ; Changed prévient à chaque sélection (index du bouton).
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public class Choice : MonoBehaviour
    {
        [SerializeField] Button[] options;
        [SerializeField] int selected;
        [SerializeField] Color active = new Color(1f, 0.77254903f, 0.19215687f, 1f);
        [SerializeField] Color idle = new Color(0.35f, 0.35f, 0.35f, 1f);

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
            Select(selected);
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
            for (var option = 0; option < options.Length; option++)
            {
                options[option].targetGraphic.color = option == index ? active : idle;
            }
            Changed?.Invoke(index);
        }
    }
}
