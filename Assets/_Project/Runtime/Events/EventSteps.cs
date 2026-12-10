// Les events donnés par le serveur (le tuto en est un) : une étape = un lieu, une réplique, une action.
// L'étape courante de l'event actif est publiée dans DialogRules (sa règle de dialogue) et dans DialogContext (son nom).
// Elle se valide quand la main a fini ses cibles (interaction forcée) ; sans main, EventTap la valide au tap.
using System;
using Project.Network;
using Project.Save;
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

        static async void OnHandFinished()
        {
            var step = Step;
            if (step != null && !string.IsNullOrEmpty(step.hand))
            {
                await Advance(step.step);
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
                place = step.place,
                situation = step.line,
                variants = new DialogVariant[0],
                handTarget = step.hand,
                handEach = step.each,
                left = step.left,
                center = step.center,
                right = step.right,
                alternate = step.alternate,
                bubble = (BubbleKind)step.bubble,
                bottom = step.bottom,
                offset = step.offset,
                offsetX = step.offsetX
            };
        }
    }
}
