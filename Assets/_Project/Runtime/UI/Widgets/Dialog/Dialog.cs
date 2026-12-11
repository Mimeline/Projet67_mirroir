// Dialogue : Use choisit le type de bulle, Say joue une réplique du Google Sheet (cast : l'avatar de celui qui parle apparaît à droite), Show affiche un texte libre, Hide la cache.
// Si la réplique est introuvable, la bulle se cache.
using System.Collections;
using Project.Sheets;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public class Dialog : MonoBehaviour
    {
        [SerializeField] Fade fade;
        [SerializeField] Stage stage;
        [SerializeField] Bubble[] bubbles;

        Bubble current;

        public Bubble Use(BubbleKind kind)
        {
            for (var index = 0; index < bubbles.Length; index++)
            {
                bubbles[index].gameObject.SetActive(index == (int)kind);
            }
            current = bubbles[(int)kind];
            return current;
        }

        public void Show(string text = null)
        {
            if (text != null)
            {
                current.SetText(text);
            }
            fade.Set(true);
        }

        public void Hide()
        {
            StopAllCoroutines();
            fade.Set(false);
        }

        public void Say(
            string situation,
            string variant = null,
            bool cast = false)
        {
            StopAllCoroutines();
            StartCoroutine(Speak(
                situation,
                variant,
                cast));
        }

        IEnumerator Speak(
            string situation,
            string variant,
            bool cast)
        {
            yield return SheetStore.Load(
                Dialogs.Tab,
                Portraits.PoseTab,
                Portraits.ExpressionTab);
            if (!Dialogs.Find(
                situation,
                variant,
                out var line))
            {
                Debug.LogWarning("Dialogs : situation " + situation + " introuvable");
                Hide();
                yield break;
            }
            if (cast)
            {
                stage.Present(
                    "",
                    "",
                    line.speaker,
                    false);
            }
            stage.Apply(line);
            current.Fill(
                line.speaker,
                line.text,
                stage.Portrait(line.speaker));
            Show();
        }
    }
}
