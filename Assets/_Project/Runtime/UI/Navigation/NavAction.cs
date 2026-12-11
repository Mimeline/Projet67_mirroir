// Action de navigation d'un bouton : ouvrir un écran, revenir, changer de pièce, ouvrir le menu.
// Cherche le routeur au clic : le bouton reste valable dans un prefab, sans référence à la scène.
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    [RequireComponent(typeof(Button))]
    public class NavAction : MonoBehaviour
    {
        public enum Kind
        {
            Open,
            Back,
            Go,
            Menu,
        }

        [SerializeField] Kind kind;
        [SerializeField] string screen;
        [SerializeField] int room;

        public void Setup(
            Kind value,
            string screenName,
            int roomIndex)
        {
            kind = value;
            screen = screenName;
            room = roomIndex;
        }

        void Awake()
        {
            GetComponent<Button>().onClick.AddListener(Run);
        }

        void Run()
        {
            switch (kind)
            {
                case Kind.Open:
                    ScreenRouter.Instance.Open(screen);
                    break;
                case Kind.Back:
                    ScreenRouter.Instance.Back(room);
                    break;
                case Kind.Go:
                    RoomPager.Instance.Go(room);
                    break;
                default:
                    ScreenRouter.Instance.ToggleMenu();
                    break;
            }
        }
    }
}
