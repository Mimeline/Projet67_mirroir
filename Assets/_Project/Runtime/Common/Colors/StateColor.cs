// La couleur d'un état d'élément de la voiture : good, worn ou bad.
using UnityEngine;

namespace Project.Common.Colors
{
    public static class StateColor
    {
        public static bool TryOf(string state, out Color color)
        {
            switch (state)
            {
                case "good":
                    color = Palette.Good;
                    return true;
                case "worn":
                    color = Palette.Gold;
                    return true;
                case "bad":
                    color = Palette.Error;
                    return true;
                default:
                    color = Color.clear;
                    return false;
            }
        }
    }
}
