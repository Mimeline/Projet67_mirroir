// Entoure un appel serveur d'une action : bouton bloqué, roue, puis erreur visible si le serveur refuse.
using Project.Network;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI.Loading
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
            var failure = await call;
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
            if (error != null)
            {
                error.SetActive(false);
            }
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
            if (error != null)
            {
                error.SetActive(failure != null);
            }
        }
    }
}
