// Les réparations du poste 1 de l'Atelier : départ, accélération, relecture de la clé repairs de la sauvegarde.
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

        public static Awaitable Start(int slot, string car)
        {
            var body = new RepairStart();
            body.slot = slot;
            body.car = car;
            return Send(RepairRaw.Post("/repairs/start", JsonUtility.ToJson(body)), "/repairs/start");
        }

        public static Awaitable Speedup(int slot)
        {
            var body = new RepairSpeedup();
            body.slot = slot;
            return Send(RepairRaw.Post("/repairs/speedup", JsonUtility.ToJson(body)), "/repairs/speedup");
        }

        public static Awaitable Load()
        {
            return Send(RepairRaw.Get("/save"), "/save");
        }

        static async Awaitable Send(Awaitable<string> request, string path)
        {
            try
            {
                Apply(await request);
            }
            catch (ApiException error)
            {
                Debug.LogWarning($"Réparation : {path} refusé ({error.Code})");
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
