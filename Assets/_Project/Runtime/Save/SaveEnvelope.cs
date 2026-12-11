// Les appels dont la réponse enveloppe la sauvegarde dans la clé save, à côté d'autres champs : la sauvegarde est appliquée, la réponse rendue.
using Project.Network;
using UnityEngine;

namespace Project.Save
{
    public class SaveReply<T>
    {
        public ApiException Error;
        public T Value;
    }

    public static class SaveEnvelope
    {
        public static async Awaitable<SaveReply<T>> Post<T>(string path, object body)
        {
            var reply = new SaveReply<T>();
            reply.Error = await SaveCalls.Run(
                path,
                "POST",
                JsonUtility.ToJson(body),
                text =>
                {
                    SaveSync.Apply(JsonUtility.FromJson<SaveEnvelopeReply>(text).save);
                    reply.Value = JsonUtility.FromJson<T>(text);
                });
            return reply;
        }
    }
}
