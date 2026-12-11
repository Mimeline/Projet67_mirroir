// Appels HTTP au serveur du jeu : JSON en entrée et en sortie, jeton du joueur s'il existe.
// Une réponse en erreur lève ApiException avec le code renvoyé par le serveur.
using System;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace Project.Network
{
    public class ApiException : Exception
    {
        public readonly long Status;
        public readonly string Code;

        public ApiException(long status, string code) : base($"{status} {code}")
        {
            Status = status;
            Code = code;
        }
    }

    public static class Api
    {
        public static string BaseUrl = "https://gamesrv.selixy.dev";

        public static Awaitable<T> Get<T>(string path) => Send<T>(path, UnityWebRequest.kHttpVerbGET, null);

        public static Awaitable<T> Post<T>(string path, object body)
        {
            return Send<T>(path, UnityWebRequest.kHttpVerbPOST, JsonUtility.ToJson(body));
        }

        public static Awaitable<T> PostJson<T>(string path, string json)
        {
            return Send<T>(path, UnityWebRequest.kHttpVerbPOST, json);
        }

        static async Awaitable<T> Send<T>(string path, string method, string json)
        {
            using var request = new UnityWebRequest(BaseUrl + path, method);
            request.downloadHandler = new DownloadHandlerBuffer();
            if (json != null)
            {
                request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
                request.SetRequestHeader("Content-Type", "application/json");
            }
            if (Session.HasToken) request.SetRequestHeader("Authorization", $"Bearer {Session.Token}");
            await request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success) throw Failure(request);
            return JsonUtility.FromJson<T>(request.downloadHandler.text);
        }

        static ApiException Failure(UnityWebRequest request)
        {
            var text = request.downloadHandler?.text;
            var json = !string.IsNullOrEmpty(text) && text.TrimStart().StartsWith("{");
            var code = json ? JsonUtility.FromJson<ErrorReply>(text).error : request.error;
            return new ApiException(request.responseCode, code);
        }
    }
}
