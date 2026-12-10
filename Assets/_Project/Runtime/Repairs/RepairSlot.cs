// Le poste 1 de l'Atelier : libre, il ouvre le choix de la voiture ; occupé, il montre le minuteur du serveur, l'accélération et ses actions.
// Ne garde aucun état : tout vient de Repairs (la sauvegarde) et de l'horloge NetworkManager.ServerNow.
using System;
using Project.Manager;
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Repairs
{
    public class RepairSlot : MonoBehaviour
    {
        const int AtelierRoom = 3;

        [SerializeField] int slotNumber = 1;
        [SerializeField] GameObject busyView;
        [SerializeField] GameObject freeLabel;
        [SerializeField] Text timeLabel;
        [SerializeField] Button speedup;
        [SerializeField] GameObject[] withBusy;

        Button freeButton;
        bool asked;

        void Awake()
        {
            freeButton = GetComponent<Button>();
            freeButton.onClick.AddListener(() => ItemSelect.Open(RepairCars.Items(), car => Repairs.Start(slotNumber, car), AtelierRoom));
            speedup.onClick.AddListener(() => Repairs.Speedup(slotNumber));
        }

        void OnEnable()
        {
            Repairs.Changed += Refresh;
            Repairs.Load();
            Refresh();
        }

        void OnDisable()
        {
            Repairs.Changed -= Refresh;
        }

        void Update()
        {
            if (NetworkManager.Instance == null)
            {
                return;
            }
            if (!Repairs.Slots.TryGetValue(slotNumber, out var slot))
            {
                return;
            }
            var now = new DateTimeOffset(NetworkManager.Instance.ServerNow).ToUnixTimeMilliseconds();
            var remaining = Math.Max(0L, slot.ends_ms - now);
            var seconds = remaining / 1000;
            timeLabel.text = $"{seconds / 60:00}:{seconds % 60:00}";
            if (remaining > 0)
            {
                asked = false;
                return;
            }
            if (asked)
            {
                return;
            }
            asked = true;
            Repairs.Load();
        }

        void Refresh()
        {
            var busy = Repairs.Slots.ContainsKey(slotNumber);
            busyView.SetActive(busy);
            foreach (var other in withBusy)
            {
                other.SetActive(busy);
            }
            freeLabel.SetActive(!busy);
            freeButton.interactable = !busy;
        }
    }
}
