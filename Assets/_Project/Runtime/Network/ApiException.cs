// Erreur d'un appel au serveur : statut HTTP (0 sans réponse exploitable) et code renvoyé par le serveur.
using System;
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

        public static ApiException From(UnityWebRequest request)
        {
            var text = request.downloadHandler?.text;
            var code = request.error;
            if (!string.IsNullOrEmpty(text) && text.TrimStart().StartsWith("{"))
            {
                try
                {
                    code = JsonUtility.FromJson<ErrorReply>(text).error;
                }
                catch (ArgumentException)
                {
                    code = request.error;
                }
            }
            return new ApiException(request.responseCode, code);
        }
    }
}
