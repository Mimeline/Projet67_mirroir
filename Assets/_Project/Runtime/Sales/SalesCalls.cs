// Les routes /sales/list et /sales/accept et leurs corps : chaque réponse est la sauvegarde complète, appliquée par SaveCalls.
using System;
using Project.Network;
using Project.Save;
using UnityEngine;

namespace Project.Sales
{
    public static class SalesCalls
    {
        [Serializable]
        class ListBody
        {
            public string car;
            public int price;
        }

        [Serializable]
        class AcceptBody
        {
            public string car;
            public string buyer;
        }

        public static Awaitable<ApiException> List(string car, int price)
        {
            return SaveCalls.Post(
                "/sales/list",
                new ListBody
                {
                    car = car,
                    price = price
                });
        }

        public static Awaitable<ApiException> Accept(string car, string buyer)
        {
            return SaveCalls.Post(
                "/sales/accept",
                new AcceptBody
                {
                    car = car,
                    buyer = buyer
                });
        }
    }
}
