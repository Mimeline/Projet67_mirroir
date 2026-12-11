using Project.Editor.Wiring.Screens;
using Project.Editor.Wiring.Screens.Box;
using Project.Editor.Wiring.Screens.Fin;
using Project.Editor.Wiring.Screens.Inventory;
using UnityEditor;

namespace Project.Editor.Wiring
{
    public static class Wire
    {
        public static void Run()
        {
            Renaming.Run();
            BoxWiring.Apply();
            RevealWiring.Apply();
            FinWiring.Apply();
            FinCarPin.Apply();
            InventoryWiring.Apply();
            AssetDatabase.SaveAssets();
            SceneWiring.Apply();
            AssetDatabase.SaveAssets();
        }
    }
}
