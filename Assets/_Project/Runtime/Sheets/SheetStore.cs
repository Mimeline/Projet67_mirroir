// Charge les onglets JSON de StreamingAssets/Sheets et les garde en mémoire, vidée à chaque lancement.
// Load est une coroutine : elle marche aussi sur mobile et en WebGL.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace Project.Sheets
{
    public static class SheetStore
    {
        static readonly Dictionary<string, SheetTable> tables = new Dictionary<string, SheetTable>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            tables.Clear();
        }

        public static SheetTable Table(string name)
        {
            return tables.TryGetValue(name, out var table) ? table : null;
        }

        public static void Add(string name, string json)
        {
            tables[name] = new SheetTable(JsonUtility.FromJson<SheetData>(json));
        }

        public static IEnumerator Load(params string[] names)
        {
            foreach (var name in names)
            {
                if (!tables.ContainsKey(name))
                {
                    yield return Read(name);
                }
            }
        }

        static IEnumerator Read(string name)
        {
            var path = Application.streamingAssetsPath + "/Sheets/" + name + ".json";
            var url = path.Contains("://") ? path : "file://" + path;
            using (var request = UnityWebRequest.Get(url))
            {
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogWarning("Sheets : onglet " + name + " introuvable (" + request.error + ")");
                    yield break;
                }
                Add(name, request.downloadHandler.text);
            }
        }
    }
}
