// Les deux appels de l'ouverture : POST /boxes/open tire la box, POST /boxes/resolve garde ou vend ce qui est sorti.
// Open et Resolve rendent le code d'erreur du serveur (null si tout est passé) ; garage_full force le recyclage de la voiture.
using System;
using Project.Boxes.Opening.Data;
using Project.Network;
using Project.Save;
using UnityEngine;

namespace Project.Boxes.Opening
{
    [Serializable]
    public class OpenRequest
    {
        public string source;
    }

    public static class OpeningApi
    {
        public const string GarageFull = "garage_full";
        public const string NoOpening = "no_opening";

        public static async Awaitable<string> Open(string source)
        {
            try
            {
                var request = new OpenRequest
                {
                    source = source
                };
                var save = await Api.Post<SaveState>(
                    "/boxes/open",
                    request);
                SaveSync.Apply(save);
                return null;
            }
            catch (ApiException error)
            {
                var code = error.Code ?? error.Status.ToString();
                Debug.LogWarning("Box : ouverture refusée (" + code + ")");
                return code;
            }
        }

        public static async Awaitable<string> Resolve()
        {
            var error = await Send();
            if (error == GarageFull)
            {
                OpeningChoices.SetCar(OpeningChoices.Recycle);
                error = await Send();
            }
            return error;
        }

        static async Awaitable<string> Send()
        {
            try
            {
                var body = OpeningJson.Body(OpeningChoices.Car, OpeningChoices.Items);
                var save = await Api.PostJson<SaveState>(
                    "/boxes/resolve",
                    body);
                SaveSync.Apply(save);
                return null;
            }
            catch (ApiException error)
            {
                var code = error.Code ?? error.Status.ToString();
                Debug.LogWarning("Box : résolution refusée (" + code + ")");
                return code;
            }
        }
    }
}
