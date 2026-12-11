// Publie l'étape courante de l'event actif : sa règle dans DialogRules, son nom dans DialogContext.
// Remet les events à zéro à chaque démarrage et branche la fin de la main sur EventCursor.
using Project.UI;
using UnityEngine;

namespace Project.Events.Steps
{
    public static class EventPublish
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            EventSteps.Definitions = new EventDef[0];
            EventSteps.Changed -= Publish;
            EventSteps.Changed += Publish;
            Hand.Finished -= EventCursor.OnHandFinished;
            Hand.Finished += EventCursor.OnHandFinished;
            Publish();
        }

        internal static string HandStep { get; private set; } = "";

        internal static void Publish()
        {
            var step = EventSteps.Step;
            DialogRules.Set(step == null ? new DialogRule[0] : new[] { Rule(step) });
            HandStep = step == null || string.IsNullOrEmpty(step.hand) ? "" : step.step;
            DialogContext.Set(EventSteps.Current);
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
