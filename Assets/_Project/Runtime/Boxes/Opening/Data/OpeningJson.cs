// Corps JSON de POST /boxes/resolve, écrit à la main : JsonUtility ne sait pas écrire un dictionnaire.
using System.Collections.Generic;

namespace Project.Boxes.Opening.Data
{
    public static class OpeningJson
    {
        public static string Body(string car, Dictionary<string, string> items)
        {
            var fields = new List<string>();
            fields.Add("\"car\":" + Quoted(car));
            fields.Add("\"items\":" + Map(items));
            return "{" + string.Join(",", fields) + "}";
        }

        static string Quoted(string value)
        {
            if (value == null)
            {
                return "null";
            }
            var escaped = value
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"");
            return "\"" + escaped + "\"";
        }

        static string Map(Dictionary<string, string> items)
        {
            var pairs = new List<string>();
            foreach (var pair in items)
            {
                pairs.Add(Quoted(pair.Key) + ":" + Quoted(pair.Value));
            }
            return "{" + string.Join(",", pairs) + "}";
        }
    }
}
