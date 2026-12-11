// Retrouve le sprite d'une pose ou d'une expression d'un personnage (onglets Poses et Expressions).
// La colonne sprite est un chemin sous Resources/Characters/, sans extension.
using UnityEngine;

namespace Project.Sheets
{
    public static class Portraits
    {
        public const string PoseTab = "Poses";
        public const string ExpressionTab = "Expressions";

        public static Sprite Pose(string speaker, string id)
        {
            return Find(
                PoseTab,
                speaker,
                id);
        }

        public static Sprite Expression(string speaker, string id)
        {
            return Find(
                ExpressionTab,
                speaker,
                id);
        }

        static Sprite Find(
            string tab,
            string speaker,
            string id)
        {
            var table = SheetStore.Table(tab);
            if (table == null || string.IsNullOrEmpty(id))
            {
                return null;
            }
            foreach (var row in table.Where("id", id))
            {
                var owner = table.Cell(row, "speaker");
                if (owner == "" || string.Equals(
                    owner,
                    speaker,
                    System.StringComparison.OrdinalIgnoreCase))
                {
                    return Resources.Load<Sprite>("Characters/" + table.Cell(row, "sprite"));
                }
            }
            return null;
        }
    }
}
