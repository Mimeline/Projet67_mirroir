// Les appels de l'Atelier au serveur : démarrer une réparation, l'accélérer, récupérer la voiture, demander si elle est finie.
// Chaque réponse est la sauvegarde complète, appliquée par SaveCalls ; chaque appel rend l'erreur du serveur (null si tout est passé).
using System;
using Project.Common.Clock;
using Project.Network;
using Project.Save;
using UnityEngine;

namespace Project.Repairs
{
    public static class RepairCalls
    {
        const float FirstRetrySeconds = 2f;
        const float MaxRetrySeconds = 16f;

        public static Awaitable<ApiException> Start(int slot, string car)
        {
            return SaveCalls.Post(
                "/repairs/start",
                new RepairStart
                {
                    slot = slot,
                    car = car
                });
        }

        public static Awaitable<ApiException> Speedup(int slot)
        {
            return SaveCalls.Post(
                "/repairs/speedup",
                new RepairSpeedup
                {
                    slot = slot
                });
        }

        public static Awaitable<ApiException> Collect(int slot)
        {
            return SaveCalls.Post(
                "/repairs/collect",
                new RepairSpeedup
                {
                    slot = slot
                });
        }

        public static async Awaitable<bool?> Check(int slot, Func<bool> stillWanted)
        {
            var delay = FirstRetrySeconds;
            while (stillWanted())
            {
                var error = await SaveCalls.Post(
                    "/repairs/check",
                    new RepairSpeedup
                    {
                        slot = slot
                    });
                if (error == null)
                {
                    var finished = JsonUtility.FromJson<RepairCheck>(SaveSync.Current.raw).finished;
                    if (!finished)
                    {
                        await Resync();
                    }
                    return finished;
                }
                if (error.Status > 0 && error.Status < 500)
                {
                    await SaveSync.Refresh();
                    return null;
                }
                await Awaitable.WaitForSecondsAsync(delay);
                delay = Math.Min(delay * 2f, MaxRetrySeconds);
            }
            return null;
        }

        static async Awaitable Resync()
        {
            try
            {
                await ClockSync.Run();
            }
            catch (ApiException error)
            {
                Debug.LogWarning($"Horloge non recalée ({error.Code})");
            }
        }
    }
}
