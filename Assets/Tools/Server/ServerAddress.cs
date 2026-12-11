// Adresse du serveur de jeu pour les essais dans l'éditeur, gardée par poste (EditorPrefs). Vide : la prod.
// Donnée à NetworkManager.TestUrl au chargement du code et à chaque entrée en mode Play.
using Project.Manager;
using UnityEditor;
using UnityEngine;

namespace Tools.Server
{
    [InitializeOnLoad]
    public static class ServerAddress
    {
        public const string Local = "http://127.0.0.1:3260";
        const string PrefKey = "Project.Server.TestUrl";

        public static string Current
        {
            get { return EditorPrefs.GetString(PrefKey, ""); }
        }

        static ServerAddress()
        {
            Apply();
            EditorApplication.playModeStateChanged += OnPlayMode;
        }

        public static void Set(string url)
        {
            EditorPrefs.SetString(PrefKey, url.Trim());
            Apply();
        }

        static void OnPlayMode(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.ExitingEditMode)
            {
                Apply();
            }
        }

        static void Apply()
        {
            NetworkManager.TestUrl = Current;
            if (Current != "")
            {
                Debug.Log("Serveur d'essai : " + Current);
            }
        }
    }
}
