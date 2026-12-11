// Les trois couleurs du jeu, définies une seule fois : le doré, le secondaire et l'erreur.
using UnityEngine;

namespace Project.Common.Colors
{
    public static class Palette
    {
        public static readonly Color Gold = new Color(1f, 0.77254903f, 0.19215687f, 1f);
        public static readonly Color Secondary = new Color(0.3647059f, 0.39607844f, 0.46666667f, 1f);
        public static readonly Color Error = new Color(1f, 0.3019608f, 0.22745098f, 1f);
        public static readonly Color OnGold = new Color(0.11372549f, 0.078431375f, 0.023529412f, 1f);
        public static readonly Color OnSecondary = Color.white;
    }
}
