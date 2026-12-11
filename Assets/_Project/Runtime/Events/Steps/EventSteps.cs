// Les events donnés par le serveur (le tuto en est un) : l'état des étapes et leurs changements.
// Advance passe aussitôt à l'étape suivante dans le jeu et publie Advanced, que EventSync envoie au serveur.
using System;
using Project.Network;
using UnityEngine;

namespace Project.Events.Steps
{
    public static class EventSteps
    {
        public const string Done = "done";

        public static EventDef[] Definitions { get; internal set; } = new EventDef[0];

        public static event Action Changed;
        public static event Action<string, string> Advanced;

        public static string Current
        {
            get
            {
                return EventCursor.Active()?.step ?? "";
            }
        }

        public static EventStep Step
        {
            get
            {
                var active = EventCursor.Active();
                if (active == null)
                {
                    return null;
                }
                foreach (var step in active.steps)
                {
                    if (step.step == active.step)
                    {
                        return step;
                    }
                }
                return null;
            }
        }

        public static async Awaitable Load()
        {
            try
            {
                Definitions = (await Api.Get<EventsReply>("/events")).events;
                Changed?.Invoke();
            }
            catch (ApiException error)
            {
                Debug.LogWarning("Events indisponibles (" + error.Code + ")");
            }
        }

        public static void Advance(string finished)
        {
            var active = EventCursor.Active();
            if (active == null || active.step != finished)
            {
                return;
            }
            active.step = EventCursor.Following(active, finished);
            Changed?.Invoke();
            Advanced?.Invoke(active.id, finished);
        }

        public static void Settle(string eventId, string step)
        {
            foreach (var definition in Definitions)
            {
                if (definition.id == eventId && definition.step != step)
                {
                    definition.step = step;
                    Changed?.Invoke();
                }
            }
        }
    }
}
