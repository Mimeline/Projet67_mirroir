// Sauvegarde côté jeu : un cache local pour charger vite, remplacé par celle du serveur, qui fait foi.
// Le jeu ne l'écrit jamais lui-même : le serveur la modifie lors des actions de jeu et la renvoie.
using System;
using Project.Network;
using UnityEngine;

namespace Project.Save
{
    public static class SaveSync
    {
        public static SaveState Current { get; private set; }

        public static event Action<SaveState> Changed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            Current = null;
        }

        public static async Awaitable SyncAtStartup()
        {
            Current = Application.isEditor ? null : LocalSave.Read();
            if (Current != null) Changed?.Invoke(Current);
            await Refresh();
        }

        public static async Awaitable Refresh()
        {
            try
            {
                Apply(await Api.Get<SaveState>("/save"));
            }
            catch (ApiException error)
            {
                Debug.LogWarning($"Sauvegarde du serveur indisponible ({error.Message}) : le cache reste affiché.");
            }
        }

        public static void Apply(SaveState state)
        {
            LocalSave.Write(state);
            Current = state;
            Changed?.Invoke(state);
        }
    }
}
