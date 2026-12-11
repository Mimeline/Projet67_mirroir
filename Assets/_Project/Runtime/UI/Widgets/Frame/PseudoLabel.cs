// Écrit le pseudo du joueur (profil du serveur) dans le Text du même objet ; « Lorem ipsum » tant qu'il manque.
using Project.Network;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    [RequireComponent(typeof(Text))]
    public class PseudoLabel : MonoBehaviour
    {
        static string known;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            known = null;
        }

        async void OnEnable()
        {
            var label = GetComponent<Text>();
            if (known == null)
            {
                label.text = "Lorem ipsum";
                try
                {
                    known = (await Accounts.Me()).pseudo;
                }
                catch (ApiException error)
                {
                    Debug.LogWarning($"Pseudo indisponible ({error.Message}).");
                    return;
                }
            }
            if (label != null) label.text = known;
        }
    }
}
