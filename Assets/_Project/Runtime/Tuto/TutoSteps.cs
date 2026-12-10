// Étapes du tuto : lues dans la sauvegarde du joueur, que le serveur fait avancer.
// L'éditeur parle lui aussi au serveur (en local) : un nouvel invité repart de ScrapBox à chaque Play.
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

        public static event Action Changed;

        public static string Current
        {
            get
            {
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
                return ScrapBox;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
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
