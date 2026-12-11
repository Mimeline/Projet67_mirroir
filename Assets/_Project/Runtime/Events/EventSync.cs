// Envoi au serveur des étapes déjà avancées dans le jeu : une file, dans l'ordre, sans jamais faire attendre le joueur.
// Une étape refusée remet les events à l'état du serveur ; sa sauvegarde est appliquée à chaque réponse.
using System.Collections.Generic;
using Project.Events.Steps;
using Project.Save;
using UnityEngine;

namespace Project.Events
{
    public static class EventSync
    {
        static readonly Queue<EventAdvance> pending = new Queue<EventAdvance>();
        static bool running;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            pending.Clear();
            running = false;
            EventSteps.Advanced -= Send;
            EventSteps.Advanced += Send;
        }

        public static void Send(string eventId, string step)
        {
            pending.Enqueue(new EventAdvance
            {
                @event = eventId,
                step = step
            });
            if (!running)
            {
                Run();
            }
        }

        public static async Awaitable Drained()
        {
            while (running || pending.Count > 0)
            {
                await Awaitable.NextFrameAsync();
            }
        }

        static async void Run()
        {
            running = true;
            try
            {
                while (pending.Count > 0)
                {
                    await SendNext();
                }
            }
            finally
            {
                running = false;
            }
        }

        static async Awaitable SendNext()
        {
            var body = pending.Dequeue();
            var reply = await SaveEnvelope.Post<EventAdvanceReply>("/events/advance", body);
            if (reply.Error != null)
            {
                pending.Clear();
                await EventSteps.Load();
            }
            else if (pending.Count == 0)
            {
                EventSteps.Settle(body.@event, reply.Value.step);
            }
        }
    }
}
