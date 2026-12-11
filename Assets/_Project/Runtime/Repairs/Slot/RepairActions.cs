// Les actions d'un poste (choisir la voiture, récupérer, accélérer) : roue pendant l'appel, boutons désactivés, erreur visible en cas d'échec.
using System;
using Project.Events.Steps;
using Project.Network;
using Project.UI;
using Project.UI.Loading;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Repairs.Slot
{
    public class RepairActions
    {
        const int AtelierRoom = 3;
        const float CollectGuardSeconds = 0.6f;

        readonly int slot;
        readonly Spinner acting;
        readonly GameObject error;
        readonly Action refresh;
        float collectedAt = float.NegativeInfinity;

        public bool Busy { get; private set; }

        public bool Finished { get; set; }

        public RepairActions(
            int slot,
            Button free,
            Button speedup,
            Spinner acting,
            GameObject error,
            Action refresh)
        {
            this.slot = slot;
            this.acting = acting;
            this.error = error;
            this.refresh = refresh;
            free.onClick.AddListener(OnFree);
            speedup.onClick.AddListener(OnSpeedup);
        }

        void OnFree()
        {
            if (Finished)
            {
                Run(
                    RepairCalls.Collect(slot),
                    true);
                return;
            }
            if (Time.unscaledTime - collectedAt < CollectGuardSeconds)
            {
                return;
            }
            ItemSelect.Open(
                RepairCars.Items(),
                OnChosen,
                AtelierRoom);
        }

        void OnChosen(string car)
        {
            Run(
                RepairCalls.Start(slot, car),
                false);
        }

        void OnSpeedup()
        {
            Run(
                RepairCalls.Speedup(slot),
                false);
        }

        async void Run(
            Awaitable<ApiException> call,
            bool collecting)
        {
            Busy = true;
            refresh();
            var failure = await ActionRun.Run(
                EventGate.Watch(call),
                null,
                acting,
                error);
            if (acting == null)
            {
                return;
            }
            if (collecting && failure == null)
            {
                collectedAt = Time.unscaledTime;
            }
            Busy = false;
            refresh();
        }
    }
}
