// Déduit la mise en page d'une règle venue d'un event : la bulle de parole dans une pièce, le message dans un écran, du côté opposé à la cible de la main.
// Le serveur ne donne que le lieu, la réplique et la cible ; le placement se décide ici, d'après ce qui est affiché.
using UnityEngine;

namespace Project.UI
{
    public static class DialogAuto
    {
        const float TopOffset = 110f;
        const float BottomOffset = 80f;

        public static void Place(
            DialogRule rule,
            RectTransform[] targets,
            RectTransform root)
        {
            rule.bubble = rule.place.StartsWith(PlaceTracker.RoomPrefix) ? BubbleKind.Speech : BubbleKind.Message;
            rule.bottom = targets.Length > 0 && IsUpper(targets[0], root);
            rule.offset = rule.bottom ? BottomOffset : TopOffset;
            rule.offsetX = 0f;
        }

        static bool IsUpper(RectTransform target, RectTransform root)
        {
            var center = root.InverseTransformPoint(target.TransformPoint(target.rect.center));
            return center.y > root.rect.center.y;
        }
    }
}
