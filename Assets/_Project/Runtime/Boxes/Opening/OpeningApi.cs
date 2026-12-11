// Les deux appels de l'ouverture : POST /boxes/open tire la box, POST /boxes/resolve garde ou vend ce qui est sorti.
// Open rend le code d'erreur du serveur, Resolve l'ApiException (null si tout est passé) ; garage_full force le recyclage de la voiture.
using System;
using Project.Boxes.Opening.Data;
using Project.Events;
using Project.Events.Steps;
using Project.Network;
using Project.Save;
using Project.UI;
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
        public const string InvalidChoice = "invalid_choice";
        public const int MaxHandFrames = 30;

        public static async Awaitable<string> Open(string source)
        {
            for (var frame = 0; frame < MaxHandFrames && Hand.Busy; frame++)
            {
                await Awaitable.NextFrameAsync();
            }
            await EventSync.Drained();
            var request = new OpenRequest
            {
                source = source
            };
            return SaveCalls.Code(await SaveCalls.Post("/boxes/open", request));
        }

        public static async Awaitable<ApiException> Resolve()
        {
            var error = await Send();
            if (SaveCalls.Code(error) == GarageFull)
            {
                OpeningChoices.SetCar(OpeningChoices.Recycle);
                error = await Send();
            }
            return error;
        }

        static async Awaitable<ApiException> Send()
        {
            var body = OpeningJson.Body(OpeningChoices.Car, OpeningChoices.Items);
            return await SaveCalls.PostJson("/boxes/resolve", body);
        }
    }
}
