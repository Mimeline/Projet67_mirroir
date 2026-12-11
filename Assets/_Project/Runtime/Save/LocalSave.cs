// Sauvegarde locale : save.json dans persistentDataPath, écrite en fichier temporaire puis remplacée.
using System;
using System.IO;
using UnityEngine;

namespace Project.Save
{
    public static class LocalSave
    {
        static string FilePath => Path.Combine(Application.persistentDataPath, "save.json");

        public static SaveState Read()
        {
            if (!File.Exists(FilePath)) return null;
            try
            {
                return JsonUtility.FromJson<SaveState>(File.ReadAllText(FilePath));
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        public static void Write(SaveState file)
        {
            try
            {
                var temporary = FilePath + ".tmp";
                File.WriteAllText(temporary, JsonUtility.ToJson(file));
                if (File.Exists(FilePath)) File.Replace(
                    temporary,
                    FilePath,
                    null);
                else File.Move(temporary, FilePath);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                Debug.LogWarning($"Cache local non écrit ({error.Message})");
            }
        }
    }
}
