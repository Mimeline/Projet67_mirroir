using System;
using UnityEditor;
using UnityEngine;

namespace Project.Editor.Wiring.Tools
{
    public static class Prefabs
    {
        public static void Edit(
            string path,
            Action<GameObject> change)
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                change(root);
                PrefabUtility.SaveAsPrefabAsset(
                    root,
                    path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        public static Transform Find(
            Transform start,
            string path)
        {
            var found = start.Find(path);
            if (found == null)
            {
                throw new InvalidOperationException("Objet introuvable : " + path + " sous " + start.name);
            }
            return found;
        }

        public static void Link(
            UnityEngine.Object owner,
            string field,
            UnityEngine.Object value)
        {
            var serialized = new SerializedObject(owner);
            var property = serialized.FindProperty(field);
            if (property == null)
            {
                throw new InvalidOperationException("Champ introuvable : " + field);
            }
            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void LinkList(
            UnityEngine.Object owner,
            string field,
            UnityEngine.Object[] values)
        {
            var serialized = new SerializedObject(owner);
            var property = serialized.FindProperty(field);
            property.arraySize = values.Length;
            for (var index = 0; index < values.Length; index++)
            {
                property.GetArrayElementAtIndex(index).objectReferenceValue = values[index];
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
