// Étapes du tuto : lues dans la sauvegarde du joueur, que le serveur fait avancer.
// Dans l'éditeur, pas de sauvegarde : l'étape vit en mémoire et repart de Wreck à chaque Play.
using System;
using Project.Network;
using Project.Save;
using Project.UI;
using UnityEngine;

namespace Project.Tuto
{
    public static class TutoSteps
    {
        public const string Wreck = "wreck";
        public const string Damaged = "damaged";
        public const string RandomBoxes = "random_boxes";
        public const string Done = "done";

        const string Flag = "tuto_step";

        static readonly string[] Order = { Wreck, Damaged, RandomBoxes, Done };

        static string local = Wreck;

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
                return Wreck;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            local = Wreck;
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
