// Format JSON d'un onglet de Google Sheet : le nom, les colonnes, puis les lignes de cellules.
using System;

namespace Project.Sheets
{
    [Serializable]
    public class SheetData
    {
        public string name;
        public string[] columns;
        public SheetRow[] rows;
    }

    [Serializable]
    public class SheetsReply
    {
        public SheetData[] sheets;
    }

    [Serializable]
    public class SheetRow
    {
        public string[] cells;
    }
}
