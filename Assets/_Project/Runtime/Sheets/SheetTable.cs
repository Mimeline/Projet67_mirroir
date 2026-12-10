// Un onglet chargé : lecture des cellules par numéro de ligne et nom de colonne.
using System.Collections.Generic;

namespace Project.Sheets
{
    public class SheetTable
    {
        readonly Dictionary<string, int> columns = new Dictionary<string, int>();
        readonly SheetRow[] rows;

        public SheetTable(SheetData data)
        {
            rows = data.rows ?? new SheetRow[0];
            for (var index = 0; index < data.columns.Length; index++)
            {
                columns[data.columns[index]] = index;
            }
        }

        public int Count
        {
            get
            {
                return rows.Length;
            }
        }

        public string Cell(int row, string column)
        {
            if (!columns.TryGetValue(column, out var index) || index >= rows[row].cells.Length)
            {
                return "";
            }
            return rows[row].cells[index];
        }

        public List<int> Where(string column, string value)
        {
            var found = new List<int>();
            for (var row = 0; row < rows.Length; row++)
            {
                if (Cell(row, column) == value)
                {
                    found.Add(row);
                }
            }
            return found;
        }
    }
}
