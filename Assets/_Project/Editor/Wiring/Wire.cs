using Project.Editor.Wiring.Screens;
using UnityEditor;

namespace Project.Editor.Wiring
{
    public static class Wire
    {
        public static void Run()
        {
            BoxWiring.Apply();
            RevealWiring.Apply();
            FinWiring.Apply();
            InventoryWiring.Apply();
            AssetDatabase.SaveAssets();
            SceneWiring.Apply();
            AssetDatabase.SaveAssets();
        }
    }
}
