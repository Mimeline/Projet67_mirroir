using Project.Editor.Wiring.Tools;
using UnityEditor;
using UnityEngine;

namespace Project.Editor.Wiring
{
    public static class Renaming
    {
        static readonly string[][] Names =
        {
            new[]
            {
                Paths.Box,
                "Carton modèle",
                "CartonTemplate"
            },
            new[]
            {
                Paths.Fin,
                "Ligne modèle",
                "RowTemplate"
            },
            new[]
            {
                Paths.Fin,
                "Erreur",
                "Error"
            },
            new[]
            {
                Paths.Fin,
                "Garder",
                "Keep"
            },
            new[]
            {
                Paths.Fin,
                "Vendre",
                "Sell"
            },
            new[]
            {
                Paths.Inventory,
                "Carte modèle",
                "CardTemplate"
            },
        };

        public static void Run()
        {
            foreach (var name in Names)
            {
                if (AssetDatabase.LoadAssetAtPath<GameObject>(name[0]) == null)
                {
                    continue;
                }
                Prefabs.Edit(
                    name[0],
                    root => Rename(
                        root,
                        name[1],
                        name[2]));
            }
        }

        static void Rename(
            GameObject root,
            string oldName,
            string newName)
        {
            foreach (var candidate in root.GetComponentsInChildren<Transform>(true))
            {
                if (candidate.name == oldName)
                {
                    candidate.name = newName;
                }
            }
        }
    }
}
