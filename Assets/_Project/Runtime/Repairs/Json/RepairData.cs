// Données des réparations : une case de la clé repairs, les corps des routes, et la lecture des cases.
// JsonUtility ne lit pas les clés numériques de slots : RepairSlots.Parse les repère une à une.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Project.Repairs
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
    public class RepairSpeedup
    {
        public int slot;
    }

    public static class RepairSlots
    {
        public static Dictionary<int, RepairSlotData> Parse(string json)
        {
            var found = new Dictionary<int, RepairSlotData>();
            var start = json.IndexOf("\"repairs\"", StringComparison.Ordinal);
            if (start < 0)
            {
                return found;
            }
            foreach (Match entry in Regex.Matches(json.Substring(start), "\"(\\d+)\"\\s*:\\s*\\{([^{}]*)\\}"))
            {
                found[int.Parse(entry.Groups[1].Value)] = JsonUtility.FromJson<RepairSlotData>("{" + entry.Groups[2].Value + "}");
            }
            return found;
        }
    }
}
