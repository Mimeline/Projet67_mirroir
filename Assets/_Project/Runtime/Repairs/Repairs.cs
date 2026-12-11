// Les réparations de l'Atelier : la clé repairs de la sauvegarde, relue à chaque sauvegarde reçue du serveur.
// Les appels au serveur sont dans RepairCalls.
using System;
using System.Collections.Generic;
using Project.Repairs.Json;
using Project.Save;
using UnityEngine;

namespace Project.Repairs
{
    public static class Repairs
    {
        static Dictionary<int, RepairSlotData> slots = new Dictionary<int, RepairSlotData>();

        public static event Action Changed;

        public static IReadOnlyDictionary<int, RepairSlotData> Slots => slots;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            slots = new Dictionary<int, RepairSlotData>();
            SaveSync.Changed -= OnSave;
            SaveSync.Changed += OnSave;
        }

        static void OnSave(SaveState state)
        {
            if (state.raw == null)
            {
                return;
            }
            slots = RepairSlots.Parse(state.raw);
            Changed?.Invoke();
        }
    }
}
