// Les classes JSON des events, aux noms de champs du serveur (GET /events, POST /events/advance).
// Une étape = un lieu, une réplique, une action (la main) et la place de la bulle.
using System;
using Project.Save;

namespace Project.Events
{
    [Serializable]
    public class EventStep
    {
        public string step;
        public string place;
        public string line;
        public string hand;
        public bool each;
        public int bubble;
        public bool bottom;
        public float offset;
        public float offsetX;
        public string left;
        public string center;
        public string right;
        public bool alternate;
        public string force;
    }

    [Serializable]
    public class EventDef
    {
        public string id;
        public EventStep[] steps;
        public string step;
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
