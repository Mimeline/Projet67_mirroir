// Données des réparations : une case de la clé repairs et les corps des routes.
using System;

namespace Project.Repairs.Json
{
    [Serializable]
    public class RepairSlotData
    {
        public string car;
        public long started_ms;
        public long duration_ms;
    }

    [Serializable]
    public class RepairCheck
    {
        public bool finished;
    }

    [Serializable]
    public class RepairStart
    {
        public int slot;
        public string car;
    }

    [Serializable]
    public class RepairSlotBody
    {
        public int slot;
    }
}
