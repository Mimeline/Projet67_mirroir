using Project.Editor.Wiring.Tools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Project.Editor.Wiring
{
    public static class SceneWiring
    {
        public static void Apply()
        {
            var scene = EditorSceneManager.OpenScene(
                Paths.Scene,
                OpenSceneMode.Single);
            var screens = FindScreens(scene);
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Paths.Inventory);
            foreach (Transform child in screens)
            {
                if (PrefabUtility.GetCorrespondingObjectFromSource(child.gameObject) == asset)
                {
                    return;
                }
            }
            var created = (GameObject)PrefabUtility.InstantiatePrefab(
                asset,
                screens);
            created.SetActive(false);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        static Transform FindScreens(UnityEngine.SceneManagement.Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var candidate in root.GetComponentsInChildren<Transform>(true))
                {
                    if (candidate.name == "Screens")
                    {
                        return candidate;
                    }
                }
            }
            throw new System.InvalidOperationException("Conteneur Screens introuvable dans la scène UI");
        }
    }
}
