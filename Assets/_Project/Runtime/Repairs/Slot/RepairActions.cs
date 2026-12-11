// Les actions d'un poste (choisir la voiture, récupérer, accélérer) : roue pendant l'appel, boutons désactivés, erreur visible en cas d'échec.
using System;
using Project.Common.Actions;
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

        readonly int slot;
        readonly Spinner acting;
        readonly GameObject error;
        readonly Action refresh;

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
                Run(RepairCalls.Collect(slot));
                return;
            }
            ItemSelect.Open(
                RepairCars.Items(),
                OnChosen,
                AtelierRoom);
        }

        void OnChosen(string car)
        {
            Run(RepairCalls.Start(slot, car));
        }

        void OnSpeedup()
        {
            Run(RepairCalls.Speedup(slot));
        }

        async void Run(Awaitable<ApiException> call)
        {
            Busy = true;
            refresh();
            await ActionRun.Run(
                call,
                null,
                acting,
                error);
            if (acting == null)
            {
                return;
            }
            Busy = false;
            refresh();
        }
    }
}
