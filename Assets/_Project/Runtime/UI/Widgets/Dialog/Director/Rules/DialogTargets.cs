// Cibles de la main d'une règle : chemins séparés par « ; » depuis la racine, « /* » vise les enfants un par un ; une cible masquée reste dans la liste, la main la saute en passant à la suivante.
using System.Collections.Generic;
using UnityEngine;

namespace Project.UI
{
    public static class DialogTargets
    {
        static readonly HashSet<string> Warned = new HashSet<string>();

        public static bool WantsHand(DialogRule rule, string context)
        {
            return rule.HandPathFor(context).Length > 0;
        }

        public static RectTransform[] Targets(
            DialogRule rule,
            Transform root,
            string context)
        {
            var targets = new List<RectTransform>();
            foreach (var entry in rule.HandPathFor(context).Split(';'))
            {
                var each = rule.handEach || entry.EndsWith("/*");
                var path = entry.EndsWith("/*") ? entry.Substring(0, entry.Length - 2) : entry;
                var target = path.Length == 0 ? null : root.Find(path);
                if (target == null)
                {
                    if (path.Length > 0 && Warned.Add(path))
                    {
                        Debug.LogWarning("Chemin de main introuvable : " + path + " sous " + root.name);
                    }
                    continue;
                }
                if (!each)
                {
                    targets.Add((RectTransform)target);
                    continue;
                }
                foreach (Transform child in target)
                {
                    targets.Add((RectTransform)child);
                }
            }
            return targets.ToArray();
        }
    }
}
