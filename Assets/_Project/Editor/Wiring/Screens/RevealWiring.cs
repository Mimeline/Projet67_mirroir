using Project.Boxes.Opening.Screens;
using Project.Editor.Wiring.Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Editor.Wiring.Screens
{
    public static class RevealWiring
    {
        public static void Apply()
        {
            Prefabs.Edit(
                Paths.Reveal,
                Wire);
        }

        static void Wire(GameObject root)
        {
            if (root.GetComponent<RevealScreen>() != null)
            {
                return;
            }
            var screen = root.AddComponent<RevealScreen>();
            Text(
                screen,
                "model",
                "Column/Body/Label 2");
            Text(
                screen,
                "rarity",
                "Column/Body/Center 2/Tag 0/Label 0");
            Text(
                screen,
                "state",
                "Column/Body/Center 2/Tag 1/Label 0");
            Text(
                screen,
                "windshield",
                "Column/Body/Panel/Pare-brise/Tag 1/Label 0");
            Text(
                screen,
                "engine",
                "Column/Body/Panel/Moteur/Tag 1/Label 0");
            Text(
                screen,
                "body",
                "Column/Body/Panel/Carrosserie/Tag 1/Label 0");
            Text(
                screen,
                "tires",
                "Column/Body/Panel/Pneus/Tag 1/Label 0");
        }

        static void Text(
            RevealScreen screen,
            string field,
            string path)
        {
            Prefabs.Link(
                screen,
                field,
                Prefabs.Find(
                    screen.transform,
                    path).GetComponent<Text>());
        }
    }
}
