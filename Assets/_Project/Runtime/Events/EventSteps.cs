// Les events donnés par le serveur (le tuto en est un) : étapes, passages et scripts de dialogue.
// L'étape courante est celle de l'event actif ; elle est publiée dans le contexte du dialogue, et les règles de l'event dans DialogRules.
using System;
using Project.Network;
using Project.Save;
using Project.UI;
using UnityEngine;

namespace Project.Events
{
    public static class EventSteps
    {
        public static EventDef[] Definitions { get; private set; } = new EventDef[0];

        public static event Action Changed;

        public static EventDef Active
        {
            get
            {
                foreach (var definition in Definitions)
                {
                    if (definition.step != definition.steps[definition.steps.Length - 1])
                    {
                        return definition;
                    }
                }
                return null;
            }
        }

        public static string Current
        {
            get
            {
                return Active?.step ?? "";
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            Definitions = new EventDef[0];
            Changed -= Publish;
            Changed += Publish;
            Publish();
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

        public static async Awaitable Advance(string finished)
        {
            var active = Active;
            if (active == null)
            {
                return;
            }
            try
            {
                var reply = await Api.Post<EventAdvanceReply>("/events/advance", new EventAdvance
                {
                    @event = active.id,
                    step = finished
                });
                active.step = reply.step;
                SaveSync.Apply(reply.save);
                Changed?.Invoke();
            }
            catch (ApiException error)
            {
                Debug.LogWarning("Event : étape refusée (" + error.Code + ")");
            }
        }

        static void Publish()
        {
            var rules = new System.Collections.Generic.List<DialogRule>();
            foreach (var definition in Definitions)
            {
                rules.AddRange(definition.rules);
            }
            DialogRules.Set(rules.ToArray());
            DialogContext.Set(Current);
        }
    }
}
