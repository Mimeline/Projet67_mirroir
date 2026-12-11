// Source de la prochaine ouverture de box : la boutique la pose avant d'ouvrir ; sans elle, une box de la réserve vaut « stock », sinon « free ».
// Remise à zéro à chaque lancement.
using UnityEngine;

namespace Project.Boxes.Opening
{
    public static class OpenSource
    {
        public const string FromStock = "stock";
        public const string Free = "free";
        public const string Shop = "shop";

        static string pending;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            pending = null;
        }

        public static void Set(string source)
        {
            pending = source;
        }

        public static string Take()
        {
            var source = Stock.Opening ? FromStock : pending ?? Free;
            pending = null;
            return source;
        }
    }
}
