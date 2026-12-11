// La réserve de box du joueur (clé boxes de la sauvegarde) et son ouverture, une box à la fois.
// L'ouverture côté serveur (POST /boxes/open) est faite par l'écran des cartons : Opening/Screens/BoxScreen.cs.
using Project.Save;
using UnityEngine;

namespace Project.Boxes
{
    public static class Stock
    {
        public static bool Opening { get; private set; }

        public static int Count
        {
            get
            {
                return SaveSync.Current?.data?.boxes ?? 0;
            }
        }

        public static bool HasNext
        {
            get
            {
                return Opening && Count > 0;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            Opening = false;
        }

        public static void Begin()
        {
            Opening = Count > 0;
        }

        public static void End()
        {
            Opening = false;
        }
    }
}
