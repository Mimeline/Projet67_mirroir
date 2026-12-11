// Les réparations du poste 1 de l'Atelier : relecture de la clé repairs de la sauvegarde (les appels au serveur sont dans RepairCalls).
// Le serveur fait foi : chaque réponse est une sauvegarde complète, appliquée par SaveSync.
using System;
using System.Collections.Generic;
using Project.Network;
using Project.Save;
using UnityEngine;

namespace Project.Repairs
{
    public static class Repairs
    {
        static Dictionary<int, RepairSlotData> slots = new Dictionary<int, RepairSlotData>();

        static bool loaded;

        public static event Action Changed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            slots = new Dictionary<int, RepairSlotData>();
            loaded = false;
            SaveSync.Changed -= OnSave;
            SaveSync.Changed += OnSave;
        }

        static void OnSave(SaveState state)
        {
            if (!loaded)
            {
                Load();
            }
        }

        public static IReadOnlyDictionary<int, RepairSlotData> Slots => slots;

        public static Awaitable<string> Load()
        {
            return Send(RepairRaw.Get("/save"), "/save");
        }

        internal static async Awaitable<string> Send(Awaitable<string> request, string path)
        {
            try
            {
                var json = await request;
                Apply(json);
                return json;
            }
            catch (ApiException error)
            {
                Debug.LogWarning($"Réparation : {path} refusé ({error.Code})");
                return null;
            }
        }

        static void Apply(string json)
        {
            loaded = true;
            SaveSync.Apply(JsonUtility.FromJson<SaveState>(json));
            slots = RepairSlots.Parse(json);
            Changed?.Invoke();
        }
    }
}
