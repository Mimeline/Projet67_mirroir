// Accès typé à l'onglet Dialogs : une ligne par réplique, repérée par sa situation et sa variante.
using System.Collections.Generic;

namespace Project.Sheets
{
    public struct DialogLine
    {
        public string id;
        public string situation;
        public string variant;
        public string speaker;
        public string pose;
        public string expression;
        public string text;
    }

    public static class Dialogs
    {
        public const string Tab = "Dialogs";

        public static bool Find(string situation, string variant, out DialogLine line)
        {
            line = default;
            var table = SheetStore.Table(Tab);
            if (table == null)
            {
                return false;
            }
            foreach (var row in table.Where("situation", situation))
            {
                if (string.IsNullOrEmpty(variant) || table.Cell(row, "variant") == variant)
                {
                    line = Read(table, row);
                    return true;
                }
            }
            return false;
        }

        public static List<string> Variants(string situation)
        {
            var variants = new List<string>();
            var table = SheetStore.Table(Tab);
            if (table == null)
            {
                return variants;
            }
            foreach (var row in table.Where("situation", situation))
            {
                variants.Add(table.Cell(row, "variant"));
            }
            return variants;
        }

        static DialogLine Read(SheetTable table, int row)
        {
            return new DialogLine
            {
                id = table.Cell(row, "id"),
                situation = table.Cell(row, "situation"),
                variant = table.Cell(row, "variant"),
                speaker = table.Cell(row, "speaker"),
                pose = table.Cell(row, "pose"),
                expression = table.Cell(row, "expression"),
                text = table.Cell(row, "text")
            };
        }
    }
}
