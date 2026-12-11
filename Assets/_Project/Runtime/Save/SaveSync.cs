// Sauvegarde côté jeu : un cache local pour charger vite, remplacé par celle du serveur, qui fait foi.
// Le jeu ne l'écrit jamais lui-même : le serveur la modifie lors des actions de jeu et la renvoie.
using System;
using UnityEngine;

namespace Project.Save
{
    public static class SaveSync
    {
        static int servedVersion;

        public static SaveState Current { get; private set; }

        public static event Action<SaveState> Changed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            Current = null;
            servedVersion = 0;
        }

        public static async Awaitable SyncAtStartup()
        {
            servedVersion = 0;
            Current = Application.isEditor ? null : LocalSave.Read();
            if (Current != null) Changed?.Invoke(Current);
            await Refresh();
        }

        public static async Awaitable Refresh()
        {
            await SaveCalls.Run(
                "/save",
                "GET",
                null,
                ApplyText);
        }

        public static void ApplyText(string json)
        {
            var state = JsonUtility.FromJson<SaveState>(json);
            state.raw = json;
            Apply(state);
        }

        public static void Apply(SaveState state)
        {
            if (state.version < servedVersion)
            {
                return;
            }
            servedVersion = state.version;
            LocalSave.Write(state);
            Current = state;
            if (Changed == null)
            {
                return;
            }
            foreach (var subscriber in Changed.GetInvocationList())
            {
                try
                {
                    ((Action<SaveState>)subscriber)(state);
                }
                catch (Exception error)
                {
                    Debug.LogException(error);
                }
            }
        }
    }
}
