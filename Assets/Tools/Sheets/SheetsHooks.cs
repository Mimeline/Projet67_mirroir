// Met à jour les données du Sheet avant un build et, si le menu l'autorise, au lancement du Play.
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace Tools.Sheets
{
    public class SheetsBuild : IPreprocessBuildWithReport
    {
        public int callbackOrder
        {
            get
            {
                return 0;
            }
        }

        public void OnPreprocessBuild(BuildReport report)
        {
            SheetsFetch.Run();
        }
    }

    [InitializeOnLoad]
    public static class SheetsPlay
    {
        static SheetsPlay()
        {
            EditorApplication.playModeStateChanged += OnState;
        }

        static void OnState(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode && SheetsMenu.FetchOnPlay)
            {
                SheetsFetch.Run();
            }
        }
    }
}
