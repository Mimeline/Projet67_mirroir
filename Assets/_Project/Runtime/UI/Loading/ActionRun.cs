// Entoure un appel serveur d'une action : bouton bloqué, roue, puis erreur visible si le serveur refuse.
using Project.Events.Steps;
using Project.Network;
using Project.UI.Loading;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Common.Actions
{
    public static class ActionRun
    {
        public static async Awaitable<ApiException> Run(
            Awaitable<ApiException> call,
            Button button,
            Spinner loading,
            GameObject error)
        {
            Begin(
                button,
                loading,
                error);
            var failure = await EventGate.Watch(call);
            if (error == null)
            {
                return failure;
            }
            Finish(
                button,
                loading,
                error,
                failure);
            return failure;
        }

        static void Begin(
            Button button,
            Spinner loading,
            GameObject error)
        {
            if (button != null)
            {
                button.interactable = false;
            }
            error.SetActive(false);
            if (loading != null)
            {
                loading.Show();
            }
        }

        static void Finish(
            Button button,
            Spinner loading,
            GameObject error,
            ApiException failure)
        {
            if (loading != null)
            {
                loading.Hide();
            }
            if (button != null)
            {
                button.interactable = true;
            }
            error.SetActive(failure != null);
        }
    }
}
