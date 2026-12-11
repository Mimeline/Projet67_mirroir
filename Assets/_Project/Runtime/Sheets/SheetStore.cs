// Reçoit les onglets du Google Sheet du serveur (GET /sheets, qui lit le Sheet) et les garde en mémoire, vidée à chaque lancement.
// Load est une coroutine : un onglet absent se redemande au serveur au prochain besoin, et les appels simultanés partagent une seule requête.
using System.Collections;
using System.Collections.Generic;
using Project.Network;
using UnityEngine;

namespace Project.Sheets
{
    public static class SheetStore
    {
        static readonly Dictionary<string, SheetTable> tables = new Dictionary<string, SheetTable>();
        static SheetsReply reply;
        static bool pending;

        public static bool Failed { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            tables.Clear();
            reply = null;
            pending = false;
            Failed = false;
        }

        public static SheetTable Table(string name)
        {
            return tables.TryGetValue(name, out var table) ? table : null;
        }

        public static IEnumerator Load(params string[] names)
        {
            if (Has(names))
            {
                yield break;
            }
            if (!pending)
            {
                pending = true;
                Receive();
            }
            while (pending)
            {
                yield return null;
            }
            if (reply == null)
            {
                yield break;
            }
            foreach (var data in reply.sheets)
            {
                tables[data.name] = new SheetTable(data);
            }
        }

        static async void Receive()
        {
            reply = null;
            try
            {
                reply = await Api.Get<SheetsReply>("/sheets");
            }
            catch (ApiException error)
            {
                Debug.LogWarning("Sheets : indisponibles (" + error.Code + ")");
            }
            Failed = reply == null;
            pending = false;
        }

        static bool Has(string[] names)
        {
            foreach (var name in names)
            {
                if (!tables.ContainsKey(name))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
