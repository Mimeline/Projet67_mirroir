// Les appels de l'Atelier au serveur : démarrer une réparation, l'accélérer, récupérer la voiture.
// Chaque réponse est la sauvegarde complète, appliquée par Repairs.
using UnityEngine;

namespace Project.Repairs
{
    public static class RepairCalls
    {
        public static Awaitable Start(int slot, string car)
        {
            var body = new RepairStart();
            body.slot = slot;
            body.car = car;
            return Post("/repairs/start", JsonUtility.ToJson(body));
        }

        public static Awaitable Speedup(int slot)
        {
            return Post("/repairs/speedup", JsonUtility.ToJson(Slot(slot)));
        }

        public static Awaitable Collect(int slot)
        {
            return Post("/repairs/collect", JsonUtility.ToJson(Slot(slot)));
        }

        static RepairSpeedup Slot(int slot)
        {
            var body = new RepairSpeedup();
            body.slot = slot;
            return body;
        }

        static Awaitable Post(string path, string json)
        {
            return Repairs.Send(RepairRaw.Post(path, json), path);
        }
    }
}
