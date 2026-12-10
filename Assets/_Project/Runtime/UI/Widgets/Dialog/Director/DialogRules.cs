// Les règles de dialogue venues de l'extérieur (par exemple d'un event du serveur), qui passent avant celles de la scène.
// Le dialogue les lit sans savoir qui les pose.
using System;

namespace Project.UI
{
    public static class DialogRules
    {
        public static event Action Changed;

        public static DialogRule[] Remote { get; private set; } = new DialogRule[0];

        public static void Set(DialogRule[] rules)
        {
            Remote = rules;
            Changed?.Invoke();
        }
    }
}
