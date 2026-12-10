// Fait avancer le tuto quand le joueur quitte l'écran de fin d'une box.
// Il suit ScreenRouter ; l'étape reste donc la même pendant tout l'écran de fin.
using Project.UI;
using UnityEngine;

namespace Project.Tuto
{
    public static class TutoAdvanceOnLeave
    {
        const string Screen = "fin";

        static string last;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Watch()
        {
            last = null;
            ScreenRouter.Changed -= OnScreen;
            ScreenRouter.Changed += OnScreen;
        }

        static async void OnScreen(string screenName)
        {
            var left = last == Screen && screenName != Screen;
            last = screenName;
            var step = TutoSteps.Current;
            if (left && step != TutoSteps.Done)
            {
                await TutoSteps.Advance(step);
            }
        }
    }
}
