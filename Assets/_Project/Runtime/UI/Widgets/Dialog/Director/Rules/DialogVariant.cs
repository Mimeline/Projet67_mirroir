// Variante d'une règle de dialogue : la réplique et la cible de la main propres à un contexte.
using System;

namespace Project.UI
{
    [Serializable]
    public class DialogVariant
    {
        public string context;
        public string situation;
        public string handTarget;

        public static string SituationOf(DialogVariant variant)
        {
            return variant.situation;
        }

        public static string HandTargetOf(DialogVariant variant)
        {
            return variant.handTarget;
        }
    }
}
