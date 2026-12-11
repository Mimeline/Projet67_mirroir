// Adresse du serveur pour les essais dans l'éditeur : lit SERVER_URL dans .tools/config.env à chaque chargement du code.
// Vide ou absente : le jeu garde l'adresse de la prod.
using System.IO;
using Project.Manager;
using UnityEditor;
using UnityEngine;

namespace Project.Editor.Server
{
    [InitializeOnLoad]
    public static class ServerAddress
    {
        const string ConfigPath = ".tools/config.env";
        const string Key = "SERVER_URL=";

        static ServerAddress()
        {
            NetworkManager.TestUrl = Read();
            if (!string.IsNullOrEmpty(NetworkManager.TestUrl))
            {
                Debug.Log("Serveur d'essai : " + NetworkManager.TestUrl);
            }
        }

        static string Read()
        {
            if (!File.Exists(ConfigPath))
            {
                return "";
            }
            foreach (var line in File.ReadAllLines(ConfigPath))
            {
                if (line.StartsWith(Key))
                {
                    return line.Substring(Key.Length).Trim();
                }
            }
            return "";
        }
    }
}
