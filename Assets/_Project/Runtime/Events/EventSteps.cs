// Les events donnés par le serveur (le tuto en est un) : une étape = un lieu, une réplique, une action.
// L'étape courante de l'event actif est publiée dans DialogRules (sa règle de dialogue) et dans DialogContext (son nom).
// Elle se valide quand la main a fini ses cibles (interaction forcée) ; sans main, EventTap la valide au tap.
using System;
using Project.Network;
using Project.UI;
using UnityEngine;

namespace Project.Events
{
    public static class EventSteps
    {
        const string Done = "done";

        public static EventDef[] Definitions { get; private set; } = new EventDef[0];

        public static event Action Changed;

        public static EventDef Active
        {
            get
            {
                foreach (var definition in Definitions)
                {
                    if (definition.step != Done)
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

        public static EventStep Step
        {
            get
            {
                var active = Active;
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

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            Definitions = new EventDef[0];
            Changed -= Publish;
            Changed += Publish;
            Hand.Finished -= OnHandFinished;
            Hand.Finished += OnHandFinished;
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

        public static void Advance(string finished)
        {
            var active = Active;
            if (active == null || active.step != finished)
            {
                return;
            }
            active.step = Following(active, finished);
            Changed?.Invoke();
            EventSync.Send(active.id, finished);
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

        static string Following(EventDef definition, string finished)
        {
            for (var index = 0; index < definition.steps.Length; index++)
            {
                if (definition.steps[index].step != finished)
                {
                    continue;
                }
                if (!string.IsNullOrEmpty(definition.steps[index].next))
                {
                    return definition.steps[index].next;
                }
                return index + 1 < definition.steps.Length ? definition.steps[index + 1].step : Done;
            }
            return Done;
        }

        static void OnHandFinished()
        {
            var step = Step;
            if (step != null && !string.IsNullOrEmpty(step.hand))
            {
                Advance(step.step);
            }
        }

        static void Publish()
        {
            var step = Step;
            DialogRules.Set(step == null ? new DialogRule[0] : new[] { Rule(step) });
            DialogContext.Set(Current);
        }

        static DialogRule Rule(EventStep step)
        {
            return new DialogRule
            {
                auto = true,
                place = step.place,
                situation = step.line,
                variants = new DialogVariant[0],
                handTarget = step.hand
            };
        }
    }
}
