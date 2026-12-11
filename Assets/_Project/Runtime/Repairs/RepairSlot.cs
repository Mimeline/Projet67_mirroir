// Le poste 1 de l'Atelier : libre, il ouvre le choix de la voiture ; en cours, il montre le minuteur ; terminé, il propose de récupérer la voiture.
// Le minuteur part de started_ms + duration_ms (horloge NetworkManager.ServerNow), puis s'écoule localement ; à zéro, RepairCalls.Check demande la fin au serveur.
using System;
using Project.Manager;
using Project.UI;
using Project.UI.Loading;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Repairs
{
    public class RepairSlot : MonoBehaviour
    {
        const int AtelierRoom = 3;
        const long RecheckMinMs = 2000L;
        const string CollectText = "Récupérer";

        [SerializeField] int slotNumber = 1;
        [SerializeField] GameObject busyView;
        [SerializeField] GameObject freeLabel;
        [SerializeField] Text timeLabel;
        [SerializeField] Spinner loading;
        [SerializeField] Button speedup;
        [SerializeField] GameObject[] withBusy;

        Button freeButton;
        Text freeText;
        string freeDefault;
        bool occupied;
        bool finished;
        bool checking;
        float deadline;
        long minLeftMs;
        int generation;

        void Awake()
        {
            freeButton = GetComponent<Button>();
            freeText = freeLabel.GetComponent<Text>();
            freeDefault = freeText.text;
            freeButton.onClick.AddListener(() =>
            {
                if (finished)
                {
                    RepairCalls.Collect(slotNumber);
                    return;
                }
                ItemSelect.Open(RepairCars.Items(), car => RepairCalls.Start(slotNumber, car), AtelierRoom);
            });
            speedup.onClick.AddListener(() => RepairCalls.Speedup(slotNumber));
        }

        void OnEnable()
        {
            finished = false;
            checking = false;
            minLeftMs = 0L;
            generation++;
            loading.Hide();
            timeLabel.enabled = true;
            Repairs.Changed += Refresh;
            Repairs.Load();
            Refresh();
        }

        void OnDisable()
        {
            Repairs.Changed -= Refresh;
        }

        async void Update()
        {
            if (!occupied || finished || checking)
            {
                return;
            }
            var left = Math.Max(0f, deadline - Time.realtimeSinceStartup);
            var seconds = (int)left;
            timeLabel.text = $"{seconds / 60:00}:{seconds % 60:00}";
            if (left > 0f)
            {
                return;
            }
            checking = true;
            var session = generation;
            loading.Show();
            timeLabel.enabled = false;
            var answer = await RepairCalls.Check(
                slotNumber,
                () => this != null && isActiveAndEnabled && session == generation);
            if (this == null || session != generation)
            {
                return;
            }
            checking = false;
            loading.Hide();
            timeLabel.enabled = true;
            if (answer == null)
            {
                return;
            }
            finished = answer.Value;
            minLeftMs = finished ? 0L : RecheckMinMs;
            Refresh();
        }

        void Refresh()
        {
            occupied = Repairs.Slots.TryGetValue(slotNumber, out var slot);
            if (occupied)
            {
                var now = NetworkManager.Instance == null ? DateTime.UtcNow : NetworkManager.Instance.ServerNow;
                var end = slot.started_ms + slot.duration_ms;
                var left = Math.Max(minLeftMs, end - new DateTimeOffset(now).ToUnixTimeMilliseconds());
                deadline = Time.realtimeSinceStartup + left / 1000f;
            }
            else
            {
                finished = false;
            }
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
