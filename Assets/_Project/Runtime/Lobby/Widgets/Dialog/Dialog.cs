// Bulle de dialogue : Say joue une réplique du Google Sheet, Show affiche un texte libre, Hide la cache.
// Si le Sheet est absent, la bulle garde son texte.
using System.Collections;
using Project.Sheets;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Lobby
{
    public class Dialog : MonoBehaviour
    {
        [SerializeField] Fade fade;
        [SerializeField] Text label;
        [SerializeField] Speaker speaker;

        public void Show(string text = null)
        {
            if (text != null)
            {
                label.text = text;
            }
            fade.Set(true);
        }

        public void Hide()
        {
            fade.Set(false);
        }

        public void Say(string situation, string variant = null)
        {
            StartCoroutine(Speak(situation, variant));
        }

        IEnumerator Speak(string situation, string variant)
        {
            yield return SheetStore.Load(Dialogs.Tab, Portraits.PoseTab, Portraits.ExpressionTab);
            if (!Dialogs.Find(situation, variant, out var line))
            {
                Debug.LogWarning("Dialogs : situation " + situation + " introuvable");
                Show();
                yield break;
            }
            if (speaker != null)
            {
                speaker.Apply(line);
            }
            Show(line.text);
        }
    }
}
