// Cale ServerClock sur le serveur : le décalage est mesuré au milieu de l'aller-retour de /time.
using System;
using Project.Network;
using UnityEngine;

namespace Project.Common.Clock
{
    public static class ClockSync
    {
        public static async Awaitable Run()
        {
            var sent = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var reply = await Api.Get<TimeReply>("/time");
            var received = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            ServerClock.OffsetMs = reply.unix_ms - (sent + received) / 2;
        }
    }
}
