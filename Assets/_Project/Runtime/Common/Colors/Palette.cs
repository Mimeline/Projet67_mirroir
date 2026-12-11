// Les couleurs du jeu, définies une seule fois.
using UnityEngine;

namespace Project.Common.Colors
{
    public static class Palette
    {
        public static readonly Color Gold = Hex(0xFFC531);
        public static readonly Color Secondary = Hex(0x5D6577);
        public static readonly Color Error = Hex(0xFF4D3A);
        public static readonly Color Gems = Hex(0x2FA8FF);
        public static readonly Color Item = Hex(0xAAB3C5);
        public static readonly Color Good = Hex(0x5FD068);
        public static readonly Color OnGold = Hex(0x1D1406);
        public static readonly Color OnSecondary = Color.white;

        static Color Hex(int rgb)
        {
            return new Color32(
                (byte)(rgb >> 16),
                (byte)(rgb >> 8),
                (byte)rgb,
                0xFF);
        }
    }
}
