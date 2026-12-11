// Enchaînement des cibles de la main : arrêt, cible perdue, cible suivante.
// Partage l'état de Hand (cibles en attente, cible courante).
using UnityEngine;

namespace Project.UI
{
    public partial class Hand
    {
        void Stop()
        {
            pending.Clear();
            target = null;
            holding = false;
            Busy = false;
            InputFocus.Release();
            gameObject.SetActive(false);
        }

        void Lost()
        {
            if (FocusState.Pressed)
            {
                Next(true);
                return;
            }
            Stop();
            DialogRules.Set(DialogRules.Remote);
        }

        void Next(bool touched)
        {
            if (pending.Count == 0)
            {
                Stop();
                if (touched)
                {
                    Finished?.Invoke();
                }
                return;
            }
            target = pending.Dequeue();
            holding = true;
            Busy = true;
            InputFocus.Lock(target);
            gameObject.SetActive(true);
        }
    }
}
