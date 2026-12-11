// Objet « hors ligne » unique de la scène UI : visible tant que la connexion ou /sheets n'a pas abouti.
using Project.Manager;
using Project.Sheets;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Common.Offline
{
    public class OfflineNotice : MonoBehaviour
    {
        [SerializeField] Text label;

        void Update()
        {
            label.enabled = NetworkManager.Instance == null || !NetworkManager.Instance.Connected || SheetStore.Failed;
        }
    }
}
