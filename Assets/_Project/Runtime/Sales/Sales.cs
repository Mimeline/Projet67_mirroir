// Ventes du joueur : la clé sales de la sauvegarde et la vente désignée pour les écrans (les routes sont dans SalesCalls).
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

        public static string StartPrice(int price)
        {
            return "Prix de départ : " + price + " coins";
        }
    }
}
