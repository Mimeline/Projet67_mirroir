// Fait défiler les pièces de l'interface 2D d'une à l'autre, au bouton ou au glissement.
// Prévient les onglets de la pièce courante.
using System;
using UnityEngine;

namespace Project.UI
{
    public class RoomPager : MonoBehaviour
    {
        [SerializeField] RectTransform strip;
        [SerializeField] float speed = 9f;
        [SerializeField] int current = 2;

        public static RoomPager Instance { get; private set; }
        public static event Action<int> Changed;

        readonly Swipe swipe = new Swipe();
        float scroll;

        void Awake()
        {
            Instance = this;
            scroll = current;
            Place();
        }

        void Start()
        {
            Changed?.Invoke(current);
        }

        void Update()
        {
            var step = swipe.Poll();
            Go(FocusState.Blocking ? current : current + step);
            scroll = Mathf.Lerp(
                scroll,
                current,
                speed * Time.deltaTime);
            Place();
        }

        void Place()
        {
            strip.anchorMin = new Vector2(-scroll, 0f);
            strip.anchorMax = new Vector2(1f - scroll, 1f);
            strip.offsetMin = Vector2.zero;
            strip.offsetMax = Vector2.zero;
        }

        public void Go(int room)
        {
            var next = Mathf.Clamp(
                room,
                0,
                strip.childCount - 1);
            if (next == current) return;
            current = next;
            Changed?.Invoke(current);
        }
    }
}
