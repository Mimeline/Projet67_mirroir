// Petite fenêtre de saisie d'une autre adresse de serveur (Outils > Serveur > Autre adresse…).
using UnityEditor;
using UnityEngine;

namespace Tools.Server
{
    public class ServerWindow : EditorWindow
    {
        string url;

        public static void Open()
        {
            var window = GetWindow<ServerWindow>(
                true,
                "Serveur");
            window.url = ServerAddress.Current;
            window.minSize = new Vector2(
                360f,
                70f);
        }

        void OnGUI()
        {
            url = EditorGUILayout.TextField(
                "Adresse",
                url);
            if (GUILayout.Button("Valider"))
            {
                ServerAddress.Set(url ?? "");
                Close();
            }
        }
    }
}
