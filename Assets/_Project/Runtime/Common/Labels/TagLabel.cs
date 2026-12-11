// Écrit le texte d'un tag et règle sa largeur sur ce texte, marges de 10 de chaque côté comprises.
using UnityEngine;
using UnityEngine.UI;

namespace Project.Common.Labels
{
    public static class TagLabel
    {
        const float Margin = 20f;

        public static void Set(Text label, string text)
        {
            label.text = text;
            var element = label.transform.parent.GetComponent<LayoutElement>();
            if (element != null)
            {
                element.preferredWidth = Mathf.Ceil(label.preferredWidth) + Margin;
            }
        }
    }
}
