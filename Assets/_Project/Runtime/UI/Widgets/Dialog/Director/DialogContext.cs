// Le contexte du dialogue : un texte posé de l'extérieur (par exemple l'étape du tuto), qui choisit la variante d'une règle.
// Le dialogue le lit sans savoir qui le pose.
using System;

namespace Project.UI
{
    public static class DialogContext
    {
        public static event Action Changed;

        public static string Current { get; private set; } = "";

        public static void Set(string value)
        {
            if (value == Current)
            {
                return;
            }
            Current = value;
            Changed?.Invoke();
        }
    }
}
