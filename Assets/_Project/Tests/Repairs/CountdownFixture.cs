// Base des tests du minuteur : horloge du serveur remise à zéro et poste daté sur cette horloge.
using System;
using NUnit.Framework;
using Project.Common.Clock;
using Project.Repairs.Json;

namespace Project.Tests.Repairs
{
    public abstract class CountdownFixture
    {
        protected const float Tolerance = 1.5f;

        [SetUp]
        public void ResetClock()
        {
            ServerClock.OffsetMs = 0L;
        }

        [TearDown]
        public void RestoreClock()
        {
            ServerClock.OffsetMs = 0L;
        }

        protected static RepairSlotData Slot(long startedAgoMs, long durationMs)
        {
            var now = new DateTimeOffset(ServerClock.Now).ToUnixTimeMilliseconds();
            return new RepairSlotData
            {
                car = "voiture",
                started_ms = now - startedAgoMs,
                duration_ms = durationMs
            };
        }
    }
}
