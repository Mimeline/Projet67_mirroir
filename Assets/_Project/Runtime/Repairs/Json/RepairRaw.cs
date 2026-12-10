// Appels du module Repairs qui gardent la réponse en texte, avec le même jeton et les mêmes erreurs qu'Api.
// Faits à part : Api lit la réponse avec JsonUtility, qui ne sait pas lire les slots (clés numériques).
using System.Text;
using Project.Network;
using UnityEngine;
using UnityEngine.Networking;

namespace Project.Repairs
{
    public static class RepairRaw
    {
        public static Awaitable<string> Get(string path)
        {
            return Send(path, UnityWebRequest.kHttpVerbGET, null);
        }

        public static Awaitable<string> Post(string path, string json)
        {
            return Send(path, UnityWebRequest.kHttpVerbPOST, json);
        }

        static async Awaitable<string> Send(string path, string method, string json)
        {
            using var request = new UnityWebRequest(Api.BaseUrl + path, method);
            request.downloadHandler = new DownloadHandlerBuffer();
            if (json != null)
            {
                request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
                request.SetRequestHeader("Content-Type", "application/json");
            }
            if (Session.HasToken)
            {
                request.SetRequestHeader("Authorization", $"Bearer {Session.Token}");
            }
            await request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success)
            {
                throw Failure(request);
            }
            return request.downloadHandler.text;
        }

        static ApiException Failure(UnityWebRequest request)
        {
            var text = request.downloadHandler?.text;
            var isJson = !string.IsNullOrEmpty(text) && text.TrimStart().StartsWith("{");
            var code = isJson ? JsonUtility.FromJson<ErrorReply>(text).error : request.error;
            return new ApiException(request.responseCode, code);
        }
    }
}
