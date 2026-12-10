// Étapes du tuto : lues dans la sauvegarde du joueur, que le serveur fait avancer.
// Dans l'éditeur, pas de sauvegarde : l'étape vit en mémoire et repart de RepairBox à chaque Play.
using System;
using Project.Network;
using Project.Save;
using Project.UI;
using UnityEngine;

namespace Project.Tuto
{
    public static class TutoSteps
    {
        public const string RepairBox = "repair_box";
        public const string RepairGarage = "repair_garage";
        public const string RepairSpeedup = "repair_speedup";
        public const string Sale = "sale";
        public const string ScrapBox = "scrap_box";
        public const string Gift = "gift";
        public const string Done = "done";

        const string Flag = "tuto_step";

        static readonly string[] Order = { RepairBox, RepairGarage, RepairSpeedup, Sale, ScrapBox, Gift, Done };

        static string local = RepairBox;

        public static event Action Changed;

        public static bool UsesSave
        {
            get
            {
                return !Application.isEditor;
            }
        }

        public static string Current
        {
            get
            {
                if (!UsesSave)
                {
                    return local;
                }
                var flags = SaveSync.Current?.data?.flags;
                if (flags != null)
                {
                    foreach (var flag in flags)
                    {
                        if (flag.key == Flag)
                        {
                            return flag.value;
                        }
                    }
                }
                return RepairBox;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            local = RepairBox;
            SaveSync.Changed -= OnSave;
            SaveSync.Changed += OnSave;
            Changed -= Publish;
            Changed += Publish;
            Publish();
        }

        static void OnSave(SaveState state)
        {
            Changed?.Invoke();
        }

        static void Publish()
        {
            DialogContext.Set(Current);
        }

        public static async Awaitable Advance(string finished)
        {
            if (!UsesSave)
            {
                var index = Array.IndexOf(Order, finished);
                if (finished == local && index >= 0 && index < Order.Length - 1)
                {
                    local = Order[index + 1];
                    Changed?.Invoke();
                }
                return;
            }
            try
            {
                var reply = await Api.Post<TutoReply>("/tuto/advance", new TutoFinished
                {
                    step = finished
                });
                SaveSync.Apply(reply.save);
            }
            catch (ApiException error)
            {
                Debug.LogWarning("Tuto : étape refusée (" + error.Code + ")");
            }
        }
    }
}
