// Cache un objet quand le contexte du dialogue est l'un des contextes listés, et le montre sinon.
// Il suit DialogContext, sans savoir qui le pose.
using UnityEngine;

namespace Project.UI
{
    public class ContextGate : MonoBehaviour
    {
        [SerializeField] GameObject target;
        [SerializeField] string[] hiddenIn;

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
            target.SetActive(System.Array.IndexOf(hiddenIn, DialogContext.Current) < 0);
        }
    }
}
