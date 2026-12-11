using UnityEngine;
using UnityEngine.UI;

namespace Project.Editor.Wiring.Tools
{
    public static class Layouts
    {
        public static VerticalLayoutGroup Vertical(
            GameObject target,
            float spacing,
            RectOffset padding)
        {
            var group = target.AddComponent<VerticalLayoutGroup>();
            group.spacing = spacing;
            group.padding = padding;
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = true;
            group.childForceExpandHeight = false;
            return group;
        }

        public static HorizontalLayoutGroup Horizontal(
            GameObject target,
            float spacing)
        {
            var group = target.AddComponent<HorizontalLayoutGroup>();
            group.spacing = spacing;
            group.childAlignment = TextAnchor.MiddleLeft;
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = false;
            group.childForceExpandHeight = false;
            return group;
        }

        public static GridLayoutGroup Grid(
            GameObject target,
            Vector2 cell,
            float spacing,
            int columns)
        {
            var group = target.GetComponent<GridLayoutGroup>() ?? target.AddComponent<GridLayoutGroup>();
            group.cellSize = cell;
            group.spacing = new Vector2(
                spacing,
                spacing);
            group.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            group.constraintCount = columns;
            group.childAlignment = TextAnchor.UpperCenter;
            return group;
        }
    }
}
