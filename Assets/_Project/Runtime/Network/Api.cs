// Appels HTTP au serveur du jeu : JSON en entrée et en sortie, jeton du joueur s'il existe.
// Toute erreur (réponse en erreur, délai dépassé, réponse illisible) lève ApiException.
using System;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace Project.Network
{
    public static class Api
    {
        const int TimeoutSeconds = 10;

        public static string BaseUrl = "";

        public static async Awaitable<T> Get<T>(string path)
        {
            return Parse<T>(await Text(
                path,
                UnityWebRequest.kHttpVerbGET,
                null));
        }

        public static async Awaitable<T> Post<T>(string path, object body)
        {
            return Parse<T>(await Text(
                path,
                UnityWebRequest.kHttpVerbPOST,
                JsonUtility.ToJson(body)));
        }

        public static async Awaitable<T> PostJson<T>(string path, string json)
        {
            return Parse<T>(await Text(
                path,
                UnityWebRequest.kHttpVerbPOST,
                json));
        }

        public static async Awaitable<string> Text(
            string path,
            string method,
            string json)
        {
            using var request = new UnityWebRequest(BaseUrl + path, method);
            request.timeout = TimeoutSeconds;
            request.downloadHandler = new DownloadHandlerBuffer();
            if (json != null)
            {
                request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
                request.SetRequestHeader("Content-Type", "application/json");
            }
            if (Session.HasToken) request.SetRequestHeader("Authorization", $"Bearer {Session.Token}");
            await request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success) throw ApiException.From(request);
            return request.downloadHandler.text;
        }

        static T Parse<T>(string text)
        {
            try
            {
                return JsonUtility.FromJson<T>(text);
            }
            catch (ArgumentException)
            {
                throw new ApiException(0, "invalid_response");
            }
        }
    }
}
