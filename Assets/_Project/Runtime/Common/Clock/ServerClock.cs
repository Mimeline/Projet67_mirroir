// Horloge du serveur : décalage entre l'horloge de l'appareil et celle du serveur, qui fait foi pour le temps réel.
using System;

namespace Project.Common.Clock
{
    public static class ServerClock
    {
        public static long OffsetMs;

        public static DateTime Now => DateTimeOffset.FromUnixTimeMilliseconds(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + OffsetMs).UtcDateTime;
    }
}
