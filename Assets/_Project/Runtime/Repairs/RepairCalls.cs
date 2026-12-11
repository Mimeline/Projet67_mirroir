// Les appels de l'Atelier au serveur : démarrer une réparation, l'accélérer, récupérer la voiture.
// Chaque réponse est la sauvegarde complète, appliquée par Repairs.
using UnityEngine;

namespace Project.Repairs
{
    public static class RepairCalls
    {
        public static Awaitable<string> Start(int slot, string car)
        {
            var body = new RepairStart();
            body.slot = slot;
            body.car = car;
            return Repairs.Send(RepairRaw.Post("/repairs/start", JsonUtility.ToJson(body)), "/repairs/start");
        }

        public static Awaitable<string> Speedup(int slot)
        {
            return Post("/repairs/speedup", slot);
        }

        public static Awaitable<string> Collect(int slot)
        {
            return Post("/repairs/collect", slot);
        }

        public static async Awaitable<bool?> Check(int slot)
        {
            var json = await Post("/repairs/check", slot);
            if (json == null)
            {
                return null;
            }
            return JsonUtility.FromJson<RepairCheck>(json).finished;
        }

        static Awaitable<string> Post(string path, int slot)
        {
            var body = new RepairSpeedup();
            body.slot = slot;
            return Repairs.Send(RepairRaw.Post(path, JsonUtility.ToJson(body)), path);
        }
    }
}
