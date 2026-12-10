// Télécharge chaque onglet en CSV et l'écrit en JSON dans StreamingAssets/Sheets.
// Un onglet qui échoue garde son ancien JSON.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Project.Sheets;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace Tools.Sheets
{
    public static class SheetsFetch
    {
        public static int Run()
        {
            Directory.CreateDirectory(SheetsConfig.Output);
            var done = 0;
            foreach (var tab in SheetsConfig.Tabs)
            {
                var csv = Download(tab);
                if (csv != null)
                {
                    Write(tab.name, Csv.Parse(csv));
                    done++;
                }
            }
            AssetDatabase.Refresh();
            return done;
        }

        static string Download(SheetsConfig.Tab tab)
        {
            using (var request = UnityWebRequest.Get(SheetsConfig.Url(tab.gid)))
            {
                request.timeout = 10;
                var operation = request.SendWebRequest();
                while (!operation.isDone)
                {
                    Thread.Sleep(20);
                }
                if (request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogWarning("Sheets : " + tab.name + " non téléchargé (" + request.error + "), ancien JSON conservé");
                    return null;
                }
                return request.downloadHandler.text;
            }
        }

        static void Write(string name, List<string[]> rows)
        {
            var data = new SheetData
            {
                name = name,
                columns = rows.Count > 0 ? rows[0] : new string[0],
                rows = rows.Skip(1).Where(cells => cells.Any(cell => cell != "")).Select(cells => new SheetRow { cells = cells }).ToArray()
            };
            File.WriteAllText(SheetsConfig.Output + "/" + name + ".json", JsonUtility.ToJson(data, true));
        }
    }
}
