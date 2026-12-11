// Déduit la mise en page d'une règle venue d'un event : la bulle de parole dans une pièce, le message dans un écran.
// La bulle prend le bord, haut ou bas, qui recouvre le moins la cible de la main et les boutons actifs.
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public static class DialogAuto
    {
        const float TopOffset = 110f;
        const float BottomOffset = 80f;
        const float BubbleHeight = 98f;
        const int TargetWeight = 100;

        public static void Place(
            DialogRule rule,
            RectTransform[] targets,
            RectTransform root)
        {
            rule.bubble = rule.place.StartsWith(PlaceTracker.RoomPrefix) ? BubbleKind.Speech : BubbleKind.Message;
            var top = Band(root.rect.yMax - TopOffset - BubbleHeight, root);
            var bottom = Band(root.rect.yMin + BottomOffset, root);
            var topCost = Cost(
                top,
                targets,
                root);
            var bottomCost = Cost(
                bottom,
                targets,
                root);
            var preferBottom = targets.Length > 0 && IsUpper(targets[0], root);
            rule.bottom = bottomCost < topCost || (bottomCost == topCost && preferBottom);
            rule.offset = rule.bottom ? BottomOffset : TopOffset;
            rule.offsetX = 0f;
        }

        static Rect Band(float y, RectTransform root)
        {
            return new Rect(
                root.rect.x + root.rect.width * 0.04f,
                y,
                root.rect.width * 0.92f,
                BubbleHeight);
        }

        static int Cost(
            Rect band,
            RectTransform[] targets,
            RectTransform root)
        {
            var cost = 0;
            foreach (var target in targets)
            {
                cost += band.Overlaps(Local(target, root)) ? TargetWeight : 0;
            }
            foreach (var button in root.GetComponentsInChildren<Button>(false))
            {
                var rect = (RectTransform)button.transform;
                cost += button.IsInteractable() && band.Overlaps(Local(rect, root)) ? 1 : 0;
            }
            return cost;
        }

        static Rect Local(RectTransform target, RectTransform root)
        {
            var corners = new Vector3[4];
            target.GetWorldCorners(corners);
            var low = root.InverseTransformPoint(corners[0]);
            var high = root.InverseTransformPoint(corners[2]);
            return Rect.MinMaxRect(
                low.x,
                low.y,
                high.x,
                high.y);
        }

        static bool IsUpper(RectTransform target, RectTransform root)
        {
            var center = root.InverseTransformPoint(target.TransformPoint(target.rect.center));
            return center.y > root.rect.center.y;
        }
    }
}
