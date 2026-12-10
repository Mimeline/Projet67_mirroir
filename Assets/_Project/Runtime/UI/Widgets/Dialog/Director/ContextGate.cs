// Quand le contexte du dialogue est l'un des contextes listés : grise un bouton (target) et cache un objet (hidden) ; sinon les rétablit.
// Il suit DialogContext, sans savoir qui le pose.
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public class ContextGate : MonoBehaviour
    {
        [SerializeField] Selectable target;
        [SerializeField] GameObject hidden;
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
            var open = System.Array.IndexOf(disabledIn, DialogContext.Current) < 0;
            if (target != null)
            {
                target.interactable = open;
            }
            if (hidden != null)
            {
                hidden.SetActive(open);
            }
        }
    }
}
