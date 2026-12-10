// Quand le contexte du dialogue est l'un des contextes listés (« * » : tout contexte non vide ; « abc* » : tout contexte qui commence par abc) : grise un bouton (target) et cache un objet (hidden) ; sinon les rétablit.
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
            var open = !Matches(DialogContext.Current);
            if (target != null)
            {
                target.interactable = open;
            }
            if (hidden != null)
            {
                hidden.SetActive(open);
            }
        }

        bool Matches(string context)
        {
            foreach (var entry in disabledIn)
            {
                var prefix = entry.EndsWith("*") ? entry.Substring(0, entry.Length - 1) : null;
                var any = prefix == "" && context != "";
                if (entry == context || any || (!string.IsNullOrEmpty(prefix) && context.StartsWith(prefix)))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
