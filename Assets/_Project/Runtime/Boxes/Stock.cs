// La réserve de box du joueur (clé boxes de la sauvegarde) et son ouverture, une box à la fois.
// Une box de la réserve est retirée par le serveur quand l'écran de révélation s'ouvre.
using Project.Network;
using Project.Save;
using Project.UI;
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
            ScreenRouter.Changed -= OnScreen;
            ScreenRouter.Changed += OnScreen;
        }

        public static void Begin()
        {
            Opening = Count > 0;
        }

        public static void End()
        {
            Opening = false;
        }

        static async void OnScreen(string screenName)
        {
            if (screenName != "revelation" || !Opening)
            {
                return;
            }
            try
            {
                var reply = await Api.Post<StockReply>("/boxes/open", new Empty());
                SaveSync.Apply(reply.save);
            }
            catch (ApiException error)
            {
                Debug.LogWarning("Box : ouverture refusée (" + error.Code + ")");
                Opening = false;
            }
        }
    }
}
