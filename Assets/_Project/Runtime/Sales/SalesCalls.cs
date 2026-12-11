// Les routes /sales/list et /sales/accept : chaque réponse est la sauvegarde complète, appliquée par SaveCalls.
using Project.Network;
using Project.Sales.Requests;
using Project.Save;
using UnityEngine;

namespace Project.Sales
{
    public static class SalesCalls
    {
        public static Awaitable<ApiException> List(string car, int price)
        {
            return SaveCalls.Post(
                "/sales/list",
                new SaleListBody
                {
                    car = car,
                    price = price
                });
        }

        public static Awaitable<ApiException> Accept(string car, string buyer)
        {
            return SaveCalls.Post(
                "/sales/accept",
                new SaleAcceptBody
                {
                    car = car,
                    buyer = buyer
                });
        }
    }
}
