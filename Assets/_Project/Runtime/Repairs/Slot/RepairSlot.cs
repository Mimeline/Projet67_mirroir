// Le poste de l'Atelier : libre, il ouvre le choix de la voiture ; en cours, il montre le minuteur ; terminé, il propose de récupérer la voiture.
// À zéro du minuteur, RepairCalls.Check demande la fin au serveur, avec la roue à la place du temps.
using Project.Save;
using Project.UI.Loading;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Repairs.Slot
{
    public class RepairSlot : MonoBehaviour
    {
        const string CollectText = "Récupérer";

        [SerializeField] int slotNumber = 1;
        [SerializeField] GameObject busyView;
        [SerializeField] GameObject freeLabel;
        [SerializeField] Text timeLabel;
        [SerializeField] Spinner loading;
        [SerializeField] Spinner acting;
        [SerializeField] GameObject error;
        [SerializeField] Button speedup;
        [SerializeField] GameObject[] withBusy;

        readonly RepairCountdown countdown = new RepairCountdown();
        Button freeButton;
        Text freeText;
        string freeDefault;
        RepairActions actions;
        bool occupied;
        bool finished;
        bool checking;
        int generation;

        void Awake()
        {
            freeButton = GetComponent<Button>();
            freeText = freeLabel.GetComponent<Text>();
            freeDefault = freeText.text;
            actions = new RepairActions(
                slotNumber,
                freeButton,
                speedup,
                acting,
                error,
                Refresh);
        }

        void OnEnable()
        {
            finished = false;
            checking = false;
            countdown.Defer(false);
            generation++;
            loading.Hide();
            acting.Hide();
            error.SetActive(false);
            timeLabel.enabled = true;
            Repairs.Changed += Refresh;
            SaveSync.Refresh();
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
            timeLabel.text = countdown.Text;
            if (countdown.Left > 0f)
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
            finished = answer == true;
            countdown.Defer(!finished);
            Refresh();
        }

        void Refresh()
        {
            occupied = Repairs.Slots.TryGetValue(slotNumber, out var slot);
            if (occupied)
            {
                countdown.Set(slot);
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
            freeButton.interactable = !running && !actions.Busy;
            speedup.interactable = !actions.Busy;
            actions.Finished = finished;
        }
    }
}
