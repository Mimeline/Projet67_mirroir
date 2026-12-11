// Le compte à rebours d'un poste : part de started_ms + duration_ms sur l'horloge du serveur, puis s'écoule localement.
using System;
using Project.Common.Clock;
using Project.Repairs.Json;
using UnityEngine;

namespace Project.Repairs.Slot
{
    public class RepairCountdown
    {
        const long RecheckMinMs = 2000L;

        float deadline;
        long minLeftMs;

        public float Left => Math.Max(0f, deadline - Time.realtimeSinceStartup);

        public string Text
        {
            get
            {
                var seconds = (int)Left;
                return $"{seconds / 60:00}:{seconds % 60:00}";
            }
        }

        public void Defer(bool wait)
        {
            minLeftMs = wait ? RecheckMinMs : 0L;
        }

        public void Set(RepairSlotData slot)
        {
            var now = new DateTimeOffset(ServerClock.Now).ToUnixTimeMilliseconds();
            var left = Math.Max(minLeftMs, slot.started_ms + slot.duration_ms - now);
            deadline = Time.realtimeSinceStartup + left / 1000f;
        }
    }
}
