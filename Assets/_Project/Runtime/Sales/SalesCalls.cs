// Les routes /sales/list et /sales/accept : chaque réponse est la sauvegarde complète, appliquée par SaveCalls.
// Run entoure un appel de la roue, du bouton désactivé et de l'erreur visible ; il rend vrai si le serveur a accepté.
using Project.Events;
using Project.Network;
using Project.Sales.Requests;
using Project.Save;
using Project.UI.Loading;
using UnityEngine;
using UnityEngine.UI;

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

        public static async Awaitable<bool> Run(Awaitable<ApiException> call, Button button, Spinner loading, GameObject error)
        {
            button.interactable = false;
            error.SetActive(false);
            loading.Show();
            var failure = await EventGate.Watch(call);
            if (button == null)
            {
                return failure == null;
            }
            loading.Hide();
            button.interactable = true;
            error.SetActive(failure != null);
            return failure == null;
        }
    }
}
