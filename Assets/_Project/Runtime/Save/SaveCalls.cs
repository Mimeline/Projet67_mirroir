// Les appels au serveur dont la réponse est la sauvegarde : envoyer, appliquer, journaliser le code reçu.
// Chaque appel rend l'erreur (null si tout est passé), jamais d'exception.
using System;
using Project.Network;
using UnityEngine;

namespace Project.Save
{
    public static class SaveCalls
    {
        public static Awaitable<ApiException> Post(string path, object body)
        {
            return PostJson(path, JsonUtility.ToJson(body));
        }

        public static Awaitable<ApiException> PostJson(string path, string json)
        {
            return Run(
                path,
                "POST",
                json,
                SaveSync.ApplyText);
        }

        public static string Code(ApiException error)
        {
            return error == null ? null : error.Code ?? error.Status.ToString();
        }

        internal static async Awaitable<ApiException> Run(
            string path,
            string method,
            string json,
            Action<string> apply)
        {
            ApiException failure;
            try
            {
                apply(await Api.Text(
                    path,
                    method,
                    json));
                return null;
            }
            catch (ApiException error)
            {
                failure = error;
            }
            catch (ArgumentException)
            {
                failure = new ApiException(0, "invalid_response");
            }
            Debug.LogWarning($"{path} refusé ({Code(failure)})");
            return failure;
        }
    }
}
