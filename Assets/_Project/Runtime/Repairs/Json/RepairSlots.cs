// Lit la clé repairs de la sauvegarde : JsonUtility ne lit pas les clés numériques de slots, on les repère une à une.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Project.Repairs.Json
{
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
