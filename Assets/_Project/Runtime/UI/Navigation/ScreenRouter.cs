// Ouvre et ferme les écrans de détail de l'interface par leur nom.
// Retrouve les écrans (ScreenPage) dans la scène ; le cadre et le menu sont posés par la scène.
using System;
using UnityEngine;

namespace Project.UI
{
    public class ScreenRouter : MonoBehaviour
    {
        public static ScreenRouter Instance { get; private set; }
        public static event Action<string> Changed;

        [SerializeField] GameObject frame;
        [SerializeField] GameObject menu;

        public void Setup(GameObject frameObject, GameObject menuObject)
        {
            frame = frameObject;
            menu = menuObject;
        }

        void Awake()
        {
            Instance = this;
            Hide();
        }

        public void Hide()
        {
            Show(null);
        }

        public void Open(string screenName)
        {
            Show(screenName);
            frame.SetActive(false);
            RoomPager.Instance.enabled = false;
        }

        public void Back(int room)
        {
            Show(null);
            menu.SetActive(false);
            frame.SetActive(true);
            RoomPager.Instance.enabled = true;
            RoomPager.Instance.Go(room);
        }

        public void ToggleMenu()
        {
            menu.SetActive(!menu.activeSelf);
        }

        void Show(string screenName)
        {
            foreach (var page in FindObjectsByType<ScreenPage>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                page.gameObject.SetActive(page.PageName == screenName);
            Changed?.Invoke(screenName);
        }
    }
}
