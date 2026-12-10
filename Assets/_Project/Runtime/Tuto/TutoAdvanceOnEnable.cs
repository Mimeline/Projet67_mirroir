// Fait avancer le tuto à chaque ouverture de l'écran qui porte ce composant (l'écran de fin d'une box).
using UnityEngine;

namespace Project.Tuto
{
    public class TutoAdvanceOnEnable : MonoBehaviour
    {
        async void OnEnable()
        {
            var step = TutoSteps.Current;
            if (step != TutoSteps.Done)
            {
                await TutoSteps.Advance(step);
            }
        }
    }
}
