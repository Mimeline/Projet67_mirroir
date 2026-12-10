// Règle du dialogue pour un lieu ("room:2" pour une pièce, le nom d'un écran sinon) : la réplique (fixe ou selon le contexte du dialogue), les avatars présents (gauche, centre, droite, montrés ensemble ou à tour de rôle), la place de la bulle et la cible de la main (un chemin qui finit par « /* » vise ses enfants un par un). `auto` : la bulle, son côté et les avatars sont déduits par DialogAuto.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.UI
{
    [Serializable]
    public class DialogVariant
    {
        public string context;
        public string situation;
        public string handTarget;
    }

    [Serializable]
    public class DialogRule
    {
        public bool auto;
        public string place;
        public string situation;
        public DialogVariant[] variants;
        public string handTarget;
        public bool handEach;
        public string left;
        public string center;
        public string right;
        public bool alternate;
        public BubbleKind bubble;
        public bool bottom;
        public float offset;
        public float offsetX;

        public static DialogRule Find(DialogRule[] rules, string place)
        {
            foreach (var rule in rules)
            {
                if (rule.place == place)
                {
                    return rule;
                }
            }
            return null;
        }

        public string SituationFor(string context)
        {
            foreach (var variant in variants)
            {
                if (variant.context == context && !string.IsNullOrEmpty(variant.situation))
                {
                    return variant.situation;
                }
            }
            return situation;
        }

        public RectTransform[] Targets(Transform root, string context)
        {
            var targets = new List<RectTransform>();
            foreach (var entry in HandPath(context).Split(';'))
            {
                var each = handEach || entry.EndsWith("/*");
                var path = entry.EndsWith("/*") ? entry.Substring(0, entry.Length - 2) : entry;
                var target = path.Length == 0 ? null : root.Find(path);
                if (target == null)
                {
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

        public bool WantsHand(string context)
        {
            return HandPath(context).Length > 0;
        }

        string HandPath(string context)
        {
            foreach (var variant in variants)
            {
                if (variant.context == context && !string.IsNullOrEmpty(variant.handTarget))
                {
                    return variant.handTarget;
                }
            }
            return handTarget ?? "";
        }

        public void PlaceOn(RectTransform rect)
        {
            var edge = bottom ? 0f : 1f;
            rect.anchorMin = new Vector2(0.04f, edge);
            rect.anchorMax = new Vector2(0.96f, edge);
            rect.pivot = new Vector2(0.5f, edge);
            rect.anchoredPosition = new Vector2(offsetX, bottom ? offset : -offset);
            rect.sizeDelta = new Vector2(0f, 98f);
        }
    }
}
