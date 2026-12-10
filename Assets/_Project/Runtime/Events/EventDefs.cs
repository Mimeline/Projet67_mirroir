// Les classes JSON des events, aux noms de champs du serveur (GET /events, POST /events/advance).
// Les règles de dialogue sont des DialogRule : le serveur les écrit avec les champs du jeu.
using System;
using Project.Save;
using Project.UI;

namespace Project.Events
{
    [Serializable]
    public class EventTransition
    {
        public string step;
        public string from;
        public string to;
    }

    [Serializable]
    public class EventDef
    {
        public string id;
        public string[] steps;
        public string step;
        public EventTransition[] transitions;
        public DialogRule[] rules;
    }

    [Serializable]
    public class EventsReply
    {
        public EventDef[] events;
    }

    [Serializable]
    public class EventAdvance
    {
        public string @event;
        public string step;
    }

    [Serializable]
    public class EventAdvanceReply
    {
        public string step;
        public SaveState save;
    }
}
