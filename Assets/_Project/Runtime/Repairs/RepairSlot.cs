// Le poste 1 de l'Atelier : libre, il ouvre le choix de la voiture ; en cours, il montre le minuteur et l'accélération ; terminé, il propose de récupérer la voiture.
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
        const string CollectText = "Récupérer";

        [SerializeField] int slotNumber = 1;
        [SerializeField] GameObject busyView;
        [SerializeField] GameObject freeLabel;
        [SerializeField] Text timeLabel;
        [SerializeField] Button speedup;
        [SerializeField] GameObject[] withBusy;

        Button freeButton;
        Text freeText;
        string freeDefault;
        bool finished;

        void Awake()
        {
            freeButton = GetComponent<Button>();
            freeText = freeLabel.GetComponent<Text>();
            freeDefault = freeText.text;
            freeButton.onClick.AddListener(OnFree);
            speedup.onClick.AddListener(() => RepairCalls.Speedup(slotNumber));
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
            if (!Repairs.Slots.TryGetValue(slotNumber, out var slot))
            {
                return;
            }
            var remaining = Remaining(slot);
            var seconds = remaining / 1000;
            timeLabel.text = $"{seconds / 60:00}:{seconds % 60:00}";
            if ((remaining == 0) != finished)
            {
                Refresh();
            }
        }

        void OnFree()
        {
            if (finished)
            {
                RepairCalls.Collect(slotNumber);
                return;
            }
            ItemSelect.Open(RepairCars.Items(), car => RepairCalls.Start(slotNumber, car), AtelierRoom);
        }

        static long Remaining(RepairSlotData slot)
        {
            if (NetworkManager.Instance == null)
            {
                return slot.ends_ms;
            }
            var now = new DateTimeOffset(NetworkManager.Instance.ServerNow).ToUnixTimeMilliseconds();
            return Math.Max(0L, slot.ends_ms - now);
        }

        void Refresh()
        {
            var occupied = Repairs.Slots.TryGetValue(slotNumber, out var slot);
            finished = occupied && Remaining(slot) == 0;
            var running = occupied && !finished;
            busyView.SetActive(running);
            foreach (var other in withBusy)
            {
                other.SetActive(running);
            }
            freeLabel.SetActive(!running);
            freeText.text = finished ? CollectText : freeDefault;
            freeButton.interactable = !running;
        }
    }
}
