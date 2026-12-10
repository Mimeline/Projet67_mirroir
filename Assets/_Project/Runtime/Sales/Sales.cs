// Ventes du joueur : la clé sales de la sauvegarde, et les routes /sales/list et /sales/accept.
// Chaque route renvoie la sauvegarde complète, appliquée comme les autres réponses du serveur.
using Project.Network;
using Project.Sales.Requests;
using Project.Save;
using UnityEngine;

namespace Project.Sales
{
    public static class Sales
    {
        static readonly SaveSale[] Empty = new SaveSale[0];

        public static string Selected { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            Selected = null;
        }

        public static SaveSale[] All
        {
            get
            {
                return SaveSync.Current?.data?.sales ?? Empty;
            }
        }

        public static SaveSale Find(string car)
        {
            foreach (var sale in All)
            {
                if (sale.car == car)
                {
                    return sale;
                }
            }
            return null;
        }

        public static void Select(string car)
        {
            Selected = car;
        }

        public static Awaitable<bool> List(string car, int price)
        {
            return Apply(Api.Post<SaveState>("/sales/list", new SaleListBody { car = car, price = price }));
        }

        public static Awaitable<bool> Accept(string car, string buyer)
        {
            return Apply(Api.Post<SaveState>("/sales/accept", new SaleAcceptBody { car = car, buyer = buyer }));
        }

        static async Awaitable<bool> Apply(Awaitable<SaveState> request)
        {
            try
            {
                SaveSync.Apply(await request);
                return true;
            }
            catch (ApiException error)
            {
                Debug.LogWarning("Vente : requête refusée (" + error.Code + ")");
                return false;
            }
        }
    }
}
