// Lecture d'un CSV (format de l'export Google Sheets) : guillemets, virgules et retours à la ligne dans les cellules.
using System.Collections.Generic;
using System.Text;

namespace Tools.Sheets
{
    public static class Csv
    {
        public static List<string[]> Parse(string text)
        {
            var rows = new List<string[]>();
            var row = new List<string>();
            var cell = new StringBuilder();
            var quoted = false;
            for (var index = 0; index < text.Length; index++)
            {
                var current = text[index];
                if (quoted && current == '"' && index + 1 < text.Length && text[index + 1] == '"')
                {
                    cell.Append('"');
                    index++;
                }
                else if (current == '"')
                {
                    quoted = !quoted;
                }
                else if (!quoted && current == ',')
                {
                    row.Add(cell.ToString());
                    cell.Clear();
                }
                else if (!quoted && (current == '\n' || current == '\r'))
                {
                    if (current == '\r' && index + 1 < text.Length && text[index + 1] == '\n')
                    {
                        index++;
                    }
                    Finish(rows, row, cell);
                }
                else
                {
                    cell.Append(current);
                }
            }
            Finish(rows, row, cell);
            return rows;
        }

        static void Finish(List<string[]> rows, List<string> row, StringBuilder cell)
        {
            if (cell.Length == 0 && row.Count == 0)
            {
                return;
            }
            row.Add(cell.ToString());
            cell.Clear();
            rows.Add(row.ToArray());
            row.Clear();
        }
    }
}
