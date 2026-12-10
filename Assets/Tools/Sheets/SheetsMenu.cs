// Menu Tools/Sheets : met à jour les données à la demande, et choisit si Play les met à jour.
using UnityEditor;
using UnityEngine;

namespace Tools.Sheets
{
    public static class SheetsMenu
    {
        const string Update = "Tools/Sheets/Mettre à jour les données";
        const string AutoPlay = "Tools/Sheets/Mettre à jour au lancement du Play";
        const string Key = "Sheets.FetchOnPlay";

        public static bool FetchOnPlay
        {
            get
            {
                return EditorPrefs.GetBool(Key, true);
            }
        }

        [MenuItem(Update)]
        static void Fetch()
        {
            Debug.Log("Sheets : " + SheetsFetch.Run() + "/" + SheetsConfig.Tabs.Length + " onglets mis à jour");
        }

        [MenuItem(AutoPlay)]
        static void Toggle()
        {
            EditorPrefs.SetBool(Key, !FetchOnPlay);
        }

        [MenuItem(AutoPlay, true)]
        static bool Check()
        {
            Menu.SetChecked(AutoPlay, FetchOnPlay);
            return true;
        }
    }
}
