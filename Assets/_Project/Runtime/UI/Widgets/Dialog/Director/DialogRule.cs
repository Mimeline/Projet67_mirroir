// Règle du dialogue pour un lieu ("room:2" pour une pièce, le nom d'un écran sinon) : la réplique (fixe ou selon le contexte du dialogue), les avatars présents (gauche, centre, droite, montrés ensemble ou à tour de rôle), la place de la bulle et la cible de la main.
using System;
using UnityEngine;

namespace Project.UI
{
    [Serializable]
    public class DialogVariant
    {
        public string context;
        public string situation;
    }

    [Serializable]
    public class DialogRule
    {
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

        public RectTransform[] Targets(Transform root)
        {
            var target = string.IsNullOrEmpty(handTarget) ? null : root.Find(handTarget);
            if (target == null)
            {
                return new RectTransform[0];
            }
            if (!handEach)
            {
                return new[] { (RectTransform)target };
            }
            var children = new RectTransform[target.childCount];
            for (var index = 0; index < children.Length; index++)
            {
                children[index] = (RectTransform)target.GetChild(index);
            }
            return children;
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
