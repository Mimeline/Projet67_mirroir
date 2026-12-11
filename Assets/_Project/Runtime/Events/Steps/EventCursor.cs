// Le déplacement dans les étapes d'un event : l'étape qui suit, et la validation par la main.

using UnityEngine;

namespace Project.Events.Steps
{
    public static class EventCursor
    {
        internal static EventDef Active()
        {
            foreach (var definition in EventSteps.Definitions)
            {
                if (definition.step != EventSteps.Done)
                {
                    return definition;
                }
            }
            return null;
        }

        internal static string Following(EventDef definition, string finished)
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
                return index + 1 < definition.steps.Length ? definition.steps[index + 1].step : EventSteps.Done;
            }
            return EventSteps.Done;
        }

        internal static async void OnHandFinished()
        {
            var step = EventSteps.Step;
            if (step == null || string.IsNullOrEmpty(step.hand))
            {
                return;
            }
            while (EventGate.Running)
            {
                await Awaitable.NextFrameAsync();
            }
            if (EventGate.TakeFailure())
            {
                EventPublish.Publish();
                return;
            }
            EventSteps.Advance(step.step);
        }

        public static void AdvanceAt(string place)
        {
            var step = EventSteps.Step;
            if (step != null && step.place == place)
            {
                EventSteps.Advance(step.step);
            }
        }
    }
}
