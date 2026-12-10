// Désactive un contrôle (grisé) quand le contexte du dialogue est l'un des contextes listés, et le réactive sinon.
// Il suit DialogContext, sans savoir qui le pose.
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public class ContextGate : MonoBehaviour
    {
        [SerializeField] Selectable target;
        [SerializeField] string[] disabledIn;

        void OnEnable()
        {
            DialogContext.Changed += Apply;
            Apply();
        }

        void OnDisable()
        {
            DialogContext.Changed -= Apply;
        }

        void Apply()
        {
            target.interactable = System.Array.IndexOf(disabledIn, DialogContext.Current) < 0;
        }
    }
}
